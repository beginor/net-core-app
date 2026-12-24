using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using NHibernate;
using NHibernate.Linq;
using Beginor.AppFx.Core;
using Beginor.NetCoreApp.Common;
using Beginor.NetCoreApp.Data.Entities;
using Beginor.NetCoreApp.Models;

namespace Beginor.NetCoreApp.Data.Repositories;

/// <summary>组织单元仓储实现</summary>
public partial class AppOrganizeUnitRepository(
    ISession session
) : Disposable, IAppOrganizeUnitRepository {

    /// <summary>搜索 组织单元 ，返回分页结果。</summary>
    public async Task<PaginatedResponseModel<AppOrganizeUnitModel>> SearchAsync(
        AppOrganizeUnitSearchModel model,
        ClaimsPrincipal user,
        CancellationToken token = default
    ) {
        var userUnitIds = user.GetOrganizeUnitIds();
        var unitIds = userUnitIds;
        if (model.OrganizeUnitId.HasValue) {
            var value = model.OrganizeUnitId.Value;
            var canView = await CanViewOrganizeUnitAsync(userUnitIds, value, token);
            if (!canView) {
                throw new InvalidOperationException($"User {user.GetUserName()} can not access organize unit {value}");
            }
            unitIds = new[] { value };
        }
        var conn = session.Connection;
        var sql = @"
            with recursive cte as (
                select p.id, p.parent_id, p.code, p.name, p.description, p.sequence, 0 as level, true as expand
                from public.app_organize_units p
                where p.is_deleted = false and p.id = any(@unitIds)
                union all
                select c.id, c.parent_id,c.code,c.name,c.description,c.sequence, (cte.level + 1) as level, false as expand
                from public.app_organize_units c
                inner join cte on cte.id = c.parent_id
                where c.is_deleted = false
            )
            select id, parent_id, code, name, description, sequence, level, expand
            from cte a
            order by a.parent_id, a.sequence;
        ";
        var models = await conn.QueryAsync<AppOrganizeUnitEntity>(sql, new { unitIds });
        var result = new PaginatedResponseModel<AppOrganizeUnitModel> {
            Data = models.Select(x => x.ToModel()).ToList()
        };
        return result;
    }

    public async Task<AppOrganizeUnitEntity> GetDefaultAsync(CancellationToken token = default) {
        var defaultId = 1L;
        var defaultUnit = await session.GetAsync<AppOrganizeUnitEntity>(defaultId, token);
        return defaultUnit;
    }

    public async Task<AppOrganizeUnitModel> GetByIdAsync(
        long id,
        ClaimsPrincipal user,
        CancellationToken token = default
    ) {
        var entity = await session.GetAsync<AppOrganizeUnitEntity>(id, token);
        if (entity == null) {
            throw new InvalidOperationException($"Organize unit {id} does not exist!");
        }
        var canView = await CanViewOrganizeUnitAsync(user.GetOrganizeUnitIds(), id, token);
        if (!canView) {
            throw new InvalidOperationException($"User {user.GetUserName()} can not access organize unit {id}");
        }
        return entity.ToModel();
    }

    public async Task DeleteAsync(
        long id,
        ClaimsPrincipal user,
        CancellationToken token = default
    ) {
        var entity = await session.GetAsync<AppOrganizeUnitEntity>(id, token);
        if (entity == null) {
            return;
        }
        var canView = await CanViewOrganizeUnitAsync(user.GetOrganizeUnitIds(), id, token);
        if (!canView) {
            throw new InvalidOperationException($"User {user.GetUserName()} can not access organize unit {id}");
        }
        entity.IsDeleted = true;
        entity.Updater = await session.LoadAsync<AppUserEntity>(user.GetUserId(), token);
        entity.UpdatedAt = DateTime.Now;
        await session.SaveAsync(entity, token);
        await session.FlushAsync(token);
    }

    public async Task<AppOrganizeUnitModel> SaveAsync(
        AppOrganizeUnitModel model,
        ClaimsPrincipal user,
        CancellationToken token = default
    ) {
        // Check parameters;
        Argument.NotNull(model, nameof(model));
        Argument.NotNull(user, nameof(user));
        long? parentId = null;
        if (!string.IsNullOrEmpty(model.ParentId)) {
            if (!long.TryParse(model.ParentId, out var parsedParentId)) {
                throw new InvalidOperationException($"Invalid parent organize unit id {model.ParentId}");
            }
            parentId = parsedParentId;
        }
        var userUnitIds = user.GetOrganizeUnitIds();
        if (parentId.HasValue) {
            var canView = await CanViewOrganizeUnitAsync(userUnitIds, parentId.Value, token);
            if (!canView) {
                throw new InvalidOperationException($"User {user.GetUserName()} can not access organize unit {parentId}");
            }
        }
        else {
            // Only users under a root unit can create a new root unit;
            var userUnits = await session.Query<AppOrganizeUnitEntity>()
                .Where(x => userUnitIds.Contains(x.Id))
                .ToListAsync(token);
            if (!userUnits.Any(x => x.ParentId == null)) {
                throw new InvalidOperationException($"User {user.GetUserName()} can not create root organize unit");
            }
        }
        // Map to entity;
        var entity = AppOrganizeUnitEntity.FromModel(model);
        var tx = session.BeginTransaction();
        try {
            var creator = await session.LoadAsync<AppUserEntity>(user.GetUserId(), token);
            // Assign creator;
            entity.Creator = creator;
            entity.CreatedAt = DateTime.Now;
            // Assign updater;
            entity.Updater = creator;
            entity.UpdatedAt = DateTime.Now;
            // Ensure not deleted.
            entity.IsDeleted = false;
            await session.SaveAsync(entity, token);
            entity.Code = await GenerateUnitCodeAsync(entity.Id, token);
            await session.SaveAsync(entity, token);
            await session.FlushAsync(token);
            session.Clear();
            await tx.CommitAsync(token);
            return entity.ToModel();
        }
        catch (Exception) {
            await tx.RollbackAsync(token);
            throw;
        }
    }

    public async Task<AppOrganizeUnitModel> UpdateAsync(
        long id,
        AppOrganizeUnitModel model,
        ClaimsPrincipal user,
        CancellationToken token = default
    ) {
        // Check parameters;
        if (id <= 0) {
            throw new ArgumentOutOfRangeException(nameof(id), "Id <= 0 !");
        }
        Argument.NotNull(model, nameof(model));
        Argument.NotNull(user, nameof(user));
        var entity = await session.GetAsync<AppOrganizeUnitEntity>(id, token);
        if (entity == null) {
            throw new InvalidOperationException($"组织单元 {id} 不存在！");
        }
        var canView = await CanViewOrganizeUnitAsync(user.GetOrganizeUnitIds(), entity.Id, token);
        if (!canView) {
            throw new InvalidOperationException($"User {user.GetUserName()} can not access organize unit {entity.Id}");
        }
        var trans = session.BeginTransaction();
        try {
            var oldParentId = entity.ParentId;
            var oldCode = entity.Code;
            entity = AppOrganizeUnitEntity.FromModel(model, entity);
            entity.Id = id;
            var updater = await session.LoadAsync<AppUserEntity>(user.GetUserId(), token);
            entity.Updater = updater;
            entity.UpdatedAt = DateTime.Now;
            await session.UpdateAsync(entity, token);
            if (entity.ParentId != oldParentId) {
                var descendants = await session.Query<AppOrganizeUnitEntity>()
                .Where(x => x.Code!.StartsWith($"{oldCode}/"))
                .ToListAsync(cancellationToken: token);
                entity.UpdatedAt = DateTime.Now;
                entity.Code = await GenerateUnitCodeAsync(entity.Id, token);
                await session.UpdateAsync(entity, token);
                foreach (var descendant in descendants) {
                    descendant.Code = await GenerateUnitCodeAsync(descendant.Id, token);
                    descendant.Updater = updater;
                    descendant.UpdatedAt = DateTime.Now;
                    await session.UpdateAsync(descendant, token);
                }
            }
            await session.FlushAsync(token);
            session.Clear();
            await trans.CommitAsync(token);
            return entity.ToModel();
        }
        catch (Exception) {
            await trans.RollbackAsync(token);
            throw;
        }
    }

    public async Task<IList<AppOrganizeUnitModel>> QueryPathAsync(
        long unitId,
        CancellationToken token = default
    ) {
        var entities = await QueryUnitPathAsync(unitId, token);
        return entities.Select(x => x.ToModel()).ToList();
    }

    public Task<bool> CanViewOrganizeUnitAsync(
        long userUnitId,
        long unitId,
        CancellationToken token = default
    ) {
        return CanViewOrganizeUnitAsync(new[] { userUnitId }, unitId, token);
    }

    public async Task<bool> CanViewOrganizeUnitAsync(
        IEnumerable<long> userUnitIds,
        long unitId,
        CancellationToken token = default
    ) {
        var units = await QueryUnitPathAsync(unitId, token);
        var idSet = userUnitIds.ToHashSet();
        return units.Any(unit => idSet.Contains(unit.Id));
    }

    public async Task<long[]> QuerySubtreeIdsAsync(
        IEnumerable<long> unitIds,
        CancellationToken token = default
    ) {
        var sql = @"
            with recursive cte as (
                select c.id
                from public.app_organize_units c
                where c.is_deleted = false and c.id = any(@unitIds)
                union all
                select c.id
                from public.app_organize_units c
                inner join cte on cte.id = c.parent_id
                where c.is_deleted = false
            ) select id from cte
        ";
        var conn = session.Connection;
        var ids = await conn.QueryAsync<long>(sql, new { unitIds = unitIds.ToArray() });
        return ids.ToArray();
    }

    public async Task<IList<AppOrganizeUnitEntity>> GetEntitiesByIdsAsync(
        IEnumerable<long> unitIds,
        CancellationToken token = default
    ) {
        var idArray = unitIds.ToArray();
        if (idArray.Length == 0) {
            return new List<AppOrganizeUnitEntity>();
        }
        return await session.Query<AppOrganizeUnitEntity>()
            .Where(x => idArray.Contains(x.Id))
            .ToListAsync(token);
    }

    private async Task<IList<AppOrganizeUnitEntity>> QueryUnitPathAsync(
        long unitId,
        CancellationToken token = default
    ) {
        var sql = @"
            with recursive cte as (
                select c.*
                from public.app_organize_units c
                where c.is_deleted = false and c.id = :unitId
                union all
                select p.*
                from public.app_organize_units p
                inner join cte on cte.parent_id = p.id
                where p.is_deleted = false
            ) select * from cte
        ";
        var query = session.CreateSQLQuery(sql).AddEntity(typeof(AppOrganizeUnitEntity));
        query.SetInt64("unitId", unitId);
        var units = await query.ListAsync<AppOrganizeUnitEntity>(token);
        return units;
    }

    public async Task<AppOrganizeUnitEntity> GetEntityByIdAsync(
        long unitId,
        ClaimsPrincipal user,
        CancellationToken token = default
    ) {
        var entity = await session.GetAsync<AppOrganizeUnitEntity>(unitId, token);
        return entity;
    }

    private async Task<string> GenerateUnitCodeAsync(
        long id,
        CancellationToken token = default
    ) {
        var units = await QueryUnitPathAsync(id, token);
        var idArr = units.Select(x => x.Id.ToString()).ToArray();
        Array.Reverse(idArr);
        var path = string.Join('/', idArr);
        return path;
    }

    public async Task CheckOrganizeUnitAsync(
        AppOrganizeUnitEntity unit,
        ClaimsPrincipal user,
        CancellationToken token = default
    ) {
        var canView = await CanViewOrganizeUnitAsync(user.GetOrganizeUnitIds(), unit.Id, token);
        if (!canView) {
            throw new InvalidOperationException(
                $"AppOrganize unit {unit.Id} is not allowed to access by user {user.GetUserName()}"
            );
        }
    }

}
