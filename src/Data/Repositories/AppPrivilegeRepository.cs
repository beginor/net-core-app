using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Beginor.AppFx.Core;
using NHibernate;
using NHibernate.AspNetCore.Identity;
using NHibernate.Linq;
using Beginor.NetCoreApp.Common;
using Beginor.NetCoreApp.Data.Entities;
using Beginor.NetCoreApp.Models;

namespace Beginor.NetCoreApp.Data.Repositories;

/// <summary>系统权限仓储实现</summary>
public partial class AppPrivilegeRepository(
    ISession session
) : Disposable, IAppPrivilegeRepository {

    public async Task<PaginatedResponseModel<AppPrivilegeModel>> SearchAsync(
        AppPrivilegeSearchModel model,
        CancellationToken token = default
    ) {
        var query = session.Query<AppPrivilegeEntity>();
        if (!string.IsNullOrEmpty(model.Module)) {
            query = query.Where(p => p.Module == model.Module);
        }
        var total = await query.LongCountAsync(token);
        var data = await query.OrderByDescending(e => e.Id)
            .Skip(model.Skip).Take(model.Take)
            .ToListAsync(token);
        return new PaginatedResponseModel<AppPrivilegeModel> {
            Total = total,
            Data = data.Select(AppPrivilegeEntity.ToModel).ToList(),
            Skip = model.Skip,
            Take = model.Take
        };
    }

    /// <summary>返回权限表的所有模块</summary>
    public async Task<IList<string>> GetModulesAsync(CancellationToken token = default) {
        var modules = await session.Query<AppPrivilegeEntity>()
            .Select(p => p.Module!)
            .Distinct()
            .ToListAsync(token);
        return modules;
    }

    /// <summary>同步必须的权限</summary>
    public async Task SyncRequiredAsync(IEnumerable<string> names, CancellationToken token = default) {
        foreach (var name in names) {
            if (string.IsNullOrEmpty(name)) {
                continue;
            }
            var exists = await session.Query<AppPrivilegeEntity>()
                .AnyAsync(e => e.Name == name, token);
            if (exists) {
                continue;
            }
            var dotIndex = name.IndexOf('.');
            var entity = new AppPrivilegeEntity {
                Name = name,
                Module = dotIndex > -1 ? name.Substring(0, dotIndex) : "Default",
                Description = string.Empty,
                IsRequired = true
            };
            await session.SaveAsync(entity, token);
        }
        await session.FlushAsync(token);
    }

    public async Task DeleteAsync(
        long id,
        CancellationToken token = default
    ) {
        var tx = session.BeginTransaction();
        try {
            var entity = await session.GetAsync<AppPrivilegeEntity>(id, token);
            if (entity == null) {
                return;
            }
            if (entity.IsRequired) {
                throw new InvalidOperationException("无法删除必须的权限！");
            }
            await session.DeleteAsync(entity, token);
            // delete privileges in role claims;
            var claims = await session.Query<IdentityRoleClaim>()
                .Where(c => c.ClaimValue == entity.Name && c.ClaimType == AppClaimTypes.Privilege)
                .ToListAsync();
            foreach (var claim in claims) {
                await session.DeleteAsync(claim, token);
            }
            await session.FlushAsync(token);
            session.Clear();
            await tx.CommitAsync();
        }
        catch (Exception) {
            tx.Rollback();
            throw;
        }
    }

    public async Task<IList<AppPrivilegeModel>> GetByNamesAsync(IList<string> names, CancellationToken token = default) {
        var entities = await session.Query<AppPrivilegeEntity>()
            .Where(p => names.Contains(p.Name!))
            .ToListAsync(token);
        return entities.Select(AppPrivilegeEntity.ToModel).ToList();
    }

    public async Task<AppPrivilegeModel> SaveAsync(AppPrivilegeModel model, CancellationToken token = default) {
        var entity = new AppPrivilegeEntity();
        AppPrivilegeEntity.FromModel(entity, model);
        await session.SaveAsync(entity, token);
        await session.FlushAsync(token);
        session.Clear();
        return AppPrivilegeEntity.ToModel(entity);
    }

    public async Task<AppPrivilegeModel?> GetByIdAsync(long id, CancellationToken token = default) {
        var entity = await session.GetAsync<AppPrivilegeEntity>(id, token);
        return entity == null ? null : AppPrivilegeEntity.ToModel(entity);
    }

    public async Task<AppPrivilegeModel> UpdateAsync(long id, AppPrivilegeModel model, CancellationToken token = default) {
        var entity = await session.LoadAsync<AppPrivilegeEntity>(id, token);
        AppPrivilegeEntity.FromModel(entity, model);
        entity.Id = id;
        await session.UpdateAsync(entity, token);
        await session.FlushAsync(token);
        session.Clear();
        return AppPrivilegeEntity.ToModel(entity);
    }

    public async Task<bool> ExistAsync(long id, CancellationToken token = default) {
        return await session.Query<AppPrivilegeEntity>()
            .AnyAsync(x => x.Id == id, token);
    }

    public async Task<IList<AppPrivilegeModel>> GetAllAsync(CancellationToken token = default) {
        var entities = await session.Query<AppPrivilegeEntity>().ToListAsync(token);
        return entities.Select(AppPrivilegeEntity.ToModel).ToList();
    }

    public async Task<long> CountAllAsync(CancellationToken token = default) {
        return await session.Query<AppPrivilegeEntity>().LongCountAsync(token);
    }

}
