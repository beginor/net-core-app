using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Beginor.AppFx.Core;
using NHibernate;
using NHibernate.Linq;
using Beginor.NetCoreApp.Data.Entities;
using Beginor.NetCoreApp.Models;

namespace Beginor.NetCoreApp.Data.Repositories;

/// <summary>程序客户端错误记录仓储实现</summary>
public partial class AppClientErrorRepository(
    ISession session
) : Disposable, IAppClientErrorRepository {

    /// <summary>搜索 程序客户端错误记录 ，返回分页结果。</summary>
    public async Task<PaginatedResponseModel<AppClientErrorModel>> SearchAsync(
        AppClientErrorSearchModel model,
        CancellationToken token = default
    ) {
        var query = session.Query<AppClientErrorEntity>();
        // todo: 添加自定义查询；
        var total = await query.LongCountAsync(token);
        var data = await query.OrderByDescending(e => e.Id)
            .Skip(model.Skip).Take(model.Take)
            .ToListAsync(token);
        return new PaginatedResponseModel<AppClientErrorModel> {
            Total = total,
            Data = data.Select(AppClientErrorEntity.ToModel).ToList(),
            Skip = model.Skip,
            Take = model.Take
        };
    }

    public async Task<AppClientErrorModel> SaveAsync(AppClientErrorModel model, CancellationToken token = default) {
        var entity = new AppClientErrorEntity();
        AppClientErrorEntity.FromModel(entity, model);
        await session.SaveAsync(entity, token);
        await session.FlushAsync(token);
        session.Clear();
        return AppClientErrorEntity.ToModel(entity);
    }

    public async Task DeleteAsync(long id, CancellationToken token = default) {
        var entity = await session.GetAsync<AppClientErrorEntity>(id, token);
        if (entity != null) {
            await session.DeleteAsync(entity, token);
            await session.FlushAsync(token);
            session.Clear();
        }
    }

    public async Task<AppClientErrorModel?> GetByIdAsync(long id, CancellationToken token = default) {
        var entity = await session.GetAsync<AppClientErrorEntity>(id, token);
        return entity == null ? null : AppClientErrorEntity.ToModel(entity);
    }

    public async Task<AppClientErrorModel> UpdateAsync(long id, AppClientErrorModel model, CancellationToken token = default) {
        var entity = await session.LoadAsync<AppClientErrorEntity>(id, token);
        AppClientErrorEntity.FromModel(entity, model);
        entity.Id = id;
        await session.UpdateAsync(entity, token);
        await session.FlushAsync(token);
        session.Clear();
        return AppClientErrorEntity.ToModel(entity);
    }

    public async Task<bool> ExistAsync(long id, CancellationToken token = default) {
        return await session.Query<AppClientErrorEntity>()
            .AnyAsync(x => x.Id == id, token);
    }

}
