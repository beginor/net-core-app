using System;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Beginor.AppFx.Core;
using Dapper;
using NHibernate;
using NHibernate.Linq;
using Beginor.NetCoreApp.Data.Entities;
using Beginor.NetCoreApp.Models;

namespace Beginor.NetCoreApp.Data.Repositories;

/// <summary>导航节点（菜单）仓储实现</summary>
public partial class AppNavItemRepository(
    ISession session
) : Disposable, IAppNavItemRepository {

    protected override void Dispose(
        bool disposing
    ) {
        base.Dispose(disposing);
        if (disposing) {
            // dispose managed resource here;
        }
    }

    public async Task DeleteAsync(
        long id,
        ClaimsPrincipal user,
        CancellationToken token = default
    ) {
        var entity = await session.GetAsync<AppNavItemEntity>(id, token);
        if (entity == null) {
            return;
        }
        entity.IsDeleted = true;
        entity.Updater = await session.LoadAsync<AppUserEntity>(user.GetUserId()!, token);
        entity.UpdatedAt = DateTime.Now;
        await session.UpdateAsync(entity, token);
        await session.FlushAsync(token);
        session.Clear();
    }

    public async Task<PaginatedResponseModel<AppNavItemModel>> SearchAsync(
        AppNavItemSearchModel model,
        CancellationToken token = default
    ) {
        var query = session.Query<AppNavItemEntity>();
        // todo: add custom query here;
        var total = await query.LongCountAsync(token);
        var data = await query.Select(x => new AppNavItemEntity {
            Id = x.Id,
            ParentId = x.ParentId,
            Title = x.Title,
            Tooltip = x.Tooltip,
            Icon = x.Icon,
            Url = x.Url,
            Sequence = x.Sequence,
            Roles = x.Roles,
            Target = x.Target,
            FrameUrl = x.FrameUrl,
            IsHidden = x.IsHidden
        }).OrderByDescending(e => e.Id)
            .Skip(model.Skip).Take(model.Take)
            .ToListAsync();
        return new PaginatedResponseModel<AppNavItemModel> {
            Total = total,
            Data = data.Select(x => x.ToModel()).ToList(),
            Skip = model.Skip,
            Take = model.Take
        };
    }

    public async Task<AppNavItemModel> SaveAsync(
        AppNavItemModel model,
        ClaimsPrincipal user,
        CancellationToken token = default
    ) {
        // Map to entity;
        var entity = new AppNavItemEntity();
        entity.FromModel(model);
        var appUser = await session.LoadAsync<AppUserEntity>(user.GetUserId(), token);
        // Assign creator;
        entity.Creator = appUser;
        entity.CreatedAt = DateTime.Now;
        // Assign updater;
        entity.Updater = appUser;
        entity.UpdatedAt = DateTime.Now;
        // Ensure not deleted.
        entity.IsDeleted = false;
        await session.SaveAsync(entity, token);
        await session.FlushAsync(token);
        session.Clear();
        return entity.ToModel();
    }

    public async Task<AppNavItemModel> UpdateAsync(
        long id,
        AppNavItemModel model,
        ClaimsPrincipal user,
        CancellationToken token = default
    ) {
        // Check parameters;
        if (id <= 0) {
            throw new ArgumentOutOfRangeException(nameof(id), "NavItemId <= 0 !");
        }
        var entity = await session.GetAsync<AppNavItemEntity>(id, token);
        if (entity == null) {
            throw new InvalidOperationException(
                $"导航节点 {id} 不存在！"
            );
        }
        entity.FromModel(model);
        entity.Id = id;
        entity.Updater = await session.LoadAsync<AppUserEntity>(user.GetUserId(), token);
        entity.UpdatedAt = DateTime.Now;
        await session.UpdateAsync(entity, token);
        await session.FlushAsync(token);
        session.Clear();
        return entity.ToModel();
    }

    public async Task<MenuNodeModel> GetMenuAsync(
        string[] roles,
        CancellationToken token = default
    ) {
        if (roles == null) {
            throw new ArgumentNullException(nameof(roles), "roles can not be null.");
        }
        var conn = session.Connection;
        // language=none
        var sql = """
              with recursive cte as (
                select p.id, p.parent_id, p.title, p.tooltip, p.icon, p.url, p.sequence, p.roles, p.target, p.frame_url, p.is_hidden
                from public.app_nav_items p
                where p.parent_id is null and p.is_deleted = false
                union all
                select c.id, c.parent_id, c.title, c.tooltip, c.icon, c.url, c.sequence, c.roles, c.target, c.frame_url, c.is_hidden
                from public.app_nav_items c
                inner join cte on cte.id = c.parent_id
                where (c.is_deleted = false) and (c.roles && @roles::character varying[])
              )
              select * from cte;
            """;
        var navItems = (await conn.QueryAsync<AppNavItemEntity>(
            new CommandDefinition(sql, new { roles }, cancellationToken: token)
        )).ToArray();
        var rootNavItem = navItems.OrderBy(n => n.Id).FirstOrDefault(n => n.ParentId == null);
        if (rootNavItem == null) {
            return new MenuNodeModel {
                Title = "Empty Menu",
                Children = Array.Empty<MenuNodeModel>()
            };
        }
        var model = new MenuNodeModel {
            Id = rootNavItem.Id.ToString(),
            Title = rootNavItem.Title,
            Url = rootNavItem.Url,
            Icon = rootNavItem.Icon,
            Tooltip = rootNavItem.Tooltip,
            IsHidden = false,
            Children = FindChildrenRecursive(rootNavItem.Id, navItems)
        };
        return model;
    }

    private static MenuNodeModel[]? FindChildrenRecursive(long id, AppNavItemEntity[] items) {
        var childCount = items.Count(item => item.ParentId == id);
        if (childCount == 0) {
            return null;
        }
        var children = items.Where(item => item.ParentId == id)
            .OrderBy(item => item.Sequence)
            .Select(item => new MenuNodeModel {
                Id = item.Id.ToString(),
                Title = item.Title,
                Url = item.Url,
                Icon = item.Icon,
                Tooltip = item.Tooltip,
                Target = item.Target,
                FrameUrl = item.FrameUrl,
                IsHidden = item.IsHidden,
                Children = FindChildrenRecursive(item.Id, items)
            });
        return children.ToArray();
    }

    public async Task<AppNavItemModel?> GetByIdAsync(
        long id,
        CancellationToken token = default
    ) {
        var entity = await session.GetAsync<AppNavItemEntity>(id, token);
        return entity?.ToModel();
    }

    public async Task<bool> ExistAsync(
        long id,
        CancellationToken token = default
    ) {
        return await session.Query<AppNavItemEntity>().AnyAsync(x => x.Id == id, token);
    }

}
