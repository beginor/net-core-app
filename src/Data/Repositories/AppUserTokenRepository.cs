using System;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Distributed;
using Beginor.AppFx.Core;
using NHibernate;
using NHibernate.Linq;
using Beginor.NetCoreApp.Common;
using Beginor.NetCoreApp.Data.Entities;
using Beginor.NetCoreApp.Models;

namespace Beginor.NetCoreApp.Data.Repositories;

/// <summary>用户凭证仓储实现</summary>
public partial class AppUserTokenRepository(
    ISession session,
    IDistributedCache cache,
    CommonOption commonOption
) : Disposable, IAppUserTokenRepository {

    /// <summary>搜索 用户凭证 ，返回分页结果。</summary>
    public async Task<PaginatedResponseModel<AppUserTokenModel>> SearchAsync(
        AppUserTokenSearchModel model,
        ClaimsPrincipal? user = null,
        CancellationToken token = default
    ) {
        var query = session.Query<AppUserTokenEntity>();
        if (user != null) {
            var userId = user.GetUserId();
            query = query.Where(e => e.User!.Id == userId);
        }
        var keywords = model.Keywords;
        if (keywords.IsNotNullOrEmpty()) {
            query = query.Where(e => e.Name!.Contains(keywords!) || e.Value == keywords);
        }
        var total = await query.LongCountAsync(token);
        var data = await query.OrderByDescending(e => e.Id)
            .Skip(model.Skip).Take(model.Take)
            .ToListAsync(token);
        return new PaginatedResponseModel<AppUserTokenModel> {
            Total = total,
            Data = data.Select(AppUserTokenEntity.ToModel).ToList(),
            Skip = model.Skip,
            Take = model.Take
        };
    }

    public async Task<AppUserTokenEntity?> GetTokenByValueAsync(string tokenValue, CancellationToken token = default) {
        var key = string.Format(CacheKeyFormat.UserToken, tokenValue);
        var entity = await cache.GetAsync<AppUserTokenEntity>(key, token);
        if (entity == null) {
            entity = await session.Query<AppUserTokenEntity>()
                .Where(tkn => tkn.Value == tokenValue)
                .Select(tk => new AppUserTokenEntity {
                    Id = tk.Id,
                    Name = tk.Name,
                    Value = tk.Value,
                    ExpiresAt = tk.ExpiresAt,
                    UpdatedAt = tk.UpdatedAt,
                    Roles = tk.Roles,
                    Privileges = tk.Privileges,
                    Urls = tk.Urls,
                    User = new AppUserEntity {
                        Id = tk.User.Id,
                        UserName = tk.User.UserName,
                        Email = tk.User.Email,
                        LockoutEnabled = tk.User.LockoutEnabled,
                        LockoutEndUnixTimeSeconds = tk.User.LockoutEndUnixTimeSeconds
                    }
                }).FirstOrDefaultAsync(token);
            if (entity != null) {
                await cache.SetAsync<AppUserTokenEntity>(
                    string.Format(CacheKeyFormat.UserToken, entity.Value!),
                    entity,
                    commonOption.Cache.MemoryExpiration,
                    token
                );
            }
        }
        return entity;
    }

    public async Task<AppUserTokenModel?> GetTokenForUserAsync(long id, ClaimsPrincipal user, CancellationToken token = default) {
        var userId = user.GetUserId();
        var entity = await session.Query<AppUserTokenEntity>()
            .FirstOrDefaultAsync(tkn => tkn.Id == id && tkn.User!.Id == userId, token);
        return entity == null ? null : AppUserTokenEntity.ToModel(entity);
    }

    public async Task SaveTokenForUserAsync(AppUserTokenModel model, ClaimsPrincipal user, CancellationToken token = default) {
        var entity = new AppUserTokenEntity();
        AppUserTokenEntity.FromModel(entity, model);
        entity.User = await session.LoadAsync<AppUserEntity>(user.GetUserId()!, token);
        entity.UpdatedAt = DateTime.Now;
        await session.SaveAsync(entity, token);
        await session.FlushAsync(token);
        session.Clear();
        model.Id = entity.Id.ToString();
        model.UpdatedAt = entity.UpdatedAt;
    }

    public async Task<bool> ExistsAsync(long id, ClaimsPrincipal user, CancellationToken token = default) {
        var userId = user.GetUserId();
        return await session.Query<AppUserTokenEntity>()
            .AnyAsync(tkn => tkn.Id == id && tkn.User!.Id == userId, token);
    }

    public async Task UpdateTokenForUserAsync(long id, AppUserTokenModel model, ClaimsPrincipal user, CancellationToken token = default) {
        var appUser = await session.LoadAsync<AppUserEntity>(user.GetUserId()!, token);
        var entity = await session.Query<AppUserTokenEntity>()
            .FirstOrDefaultAsync(tkn => tkn.Id == id && tkn.User!.Id == appUser.Id, token);
        if (entity == null) {
            throw new Exception($"entity AppUserToken with id {id} is null");
        }
        await cache.RemoveAsync(entity.Value!, token);
        AppUserTokenEntity.FromModel(entity, model);
        entity.User = appUser;
        entity.UpdatedAt = DateTime.Now;
        await session.UpdateAsync(entity, token);
        await session.FlushAsync(token);
        session.Clear();
        model.UpdatedAt = entity.UpdatedAt;
    }

    public async Task DeleteTokenForUserAsync(long id, ClaimsPrincipal user, CancellationToken token = default) {
        var userId = user.GetUserId();
        var entity = await session.Query<AppUserTokenEntity>()
            .FirstOrDefaultAsync(tkn => tkn.Id == id && tkn.User!.Id == userId, token);
        if (entity != null) {
            await cache.RemoveAsync(entity.Value!, token);
            await session.DeleteAsync(entity, token);
            await session.FlushAsync(token);
            session.Clear();
        }
    }

    public async Task<AppUserTokenModel> SaveAsync(AppUserTokenModel model, ClaimsPrincipal user, CancellationToken token = default) {
        var entity = new AppUserTokenEntity();
        AppUserTokenEntity.FromModel(entity, model);
        entity.User = await session.LoadAsync<AppUserEntity>(user.GetUserId()!, token);
        entity.UpdatedAt = DateTime.Now;
        await session.SaveAsync(entity, token);
        await session.FlushAsync(token);
        session.Clear();
        return AppUserTokenEntity.ToModel(entity);
    }

    public async Task DeleteAsync(long id, CancellationToken token = default) {
        var entity = await session.GetAsync<AppUserTokenEntity>(id, token);
        if (entity != null) {
            await cache.RemoveAsync(entity.Value!, token);
            await session.DeleteAsync(entity, token);
            await session.FlushAsync(token);
            session.Clear();
        }
    }

    public async Task<AppUserTokenModel?> GetByIdAsync(long id, CancellationToken token = default) {
        var entity = await session.GetAsync<AppUserTokenEntity>(id, token);
        return entity == null ? null : AppUserTokenEntity.ToModel(entity);
    }

    public async Task<AppUserTokenModel> UpdateAsync(long id, AppUserTokenModel model, CancellationToken token = default) {
        var entity = await session.LoadAsync<AppUserTokenEntity>(id, token);
        var oldValue = entity.Value;
        AppUserTokenEntity.FromModel(entity, model);
        entity.Id = id;
        entity.UpdatedAt = DateTime.Now;
        // Remove the cache entry of the old token value before it is overwritten;
        await cache.RemoveAsync(oldValue!, token);
        if (oldValue != entity.Value) {
            await cache.RemoveAsync(entity.Value!, token);
        }
        await session.UpdateAsync(entity, token);
        await session.FlushAsync(token);
        session.Clear();
        return AppUserTokenEntity.ToModel(entity);
    }

    public async Task<bool> ExistAsync(long id, CancellationToken token = default) {
        return await session.Query<AppUserTokenEntity>()
            .AnyAsync(x => x.Id == id, token);
    }

}
