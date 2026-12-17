using System;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Beginor.AppFx.Core;
using NHibernate;
using NHibernate.Linq;
using Beginor.NetCoreApp.Data.Entities;
using Beginor.NetCoreApp.Models;

namespace Beginor.NetCoreApp.Data.Repositories;

/// <summary>json 数据仓储实现</summary>
public partial class AppJsonDataRepository(
    ISession session
) : Disposable, IAppJsonDataRepository {

    /// <summary>搜索 json 数据 ，返回分页结果。</summary>
    public async Task<PaginatedResponseModel<AppJsonDataModel>> SearchAsync(
        AppJsonDataSearchModel model,
        CancellationToken token = default
    ) {
        var query = session.Query<AppJsonDataEntity>();
        var businessId = model.BusinessId;
        if (businessId > 0) {
            query = query.Where(x => x.BusinessId == businessId);
        }
        var name = model.Name;
        if (!string.IsNullOrEmpty(name)) {
            query = query.Where(x => x.Name.Contains(name));
        }
        var total = await query.LongCountAsync(token);
        var data = await query.Select(x => new AppJsonDataEntity {
                Id = x.Id,
                BusinessId = x.BusinessId,
                Name = x.Name,
                UpdatedAt = x.UpdatedAt,
            }).OrderByDescending(e => e.UpdatedAt)
            .Skip(model.Skip).Take(model.Take)
            .ToListAsync(token);
        var emptyElement = JsonDocument.Parse("{}").RootElement;
        foreach (var item in data) {
            item.Value = emptyElement;
        }
        return new PaginatedResponseModel<AppJsonDataModel> {
            Total = total,
            Data = data.Select(AppJsonDataEntity.ToModel).ToList(),
            Skip = model.Skip,
            Take = model.Take
        };
    }

    public async Task<AppJsonDataEntity?> GetByBusinessIdAsync(long businessId, CancellationToken token = default) {
        var entity = await session.Query<AppJsonDataEntity>().FirstOrDefaultAsync(
            x => x.BusinessId == businessId,
            token
        );
        return entity;
    }

    public async Task<AppJsonDataModel> SaveAsync(
        AppJsonDataModel model,
        CancellationToken token = default
    ) {
        var entity = new AppJsonDataEntity();
        AppJsonDataEntity.FromModel(entity, model);
        await session.SaveAsync(entity, token);
        await session.FlushAsync(token);
        session.Clear();
        return AppJsonDataEntity.ToModel(entity);
    }

    public async Task<AppJsonDataModel?> GetByIdAsync(long id, CancellationToken token = default) {
        var entity = await session.GetAsync<AppJsonDataEntity>(id, token);
        return entity == null ? null : AppJsonDataEntity.ToModel(entity);
    }

    public async Task<AppJsonDataModel> UpdateAsync(
        long id,
        AppJsonDataModel model,
        CancellationToken token = default
    ) {
        var entity = await session.LoadAsync<AppJsonDataEntity>(id, token);
        AppJsonDataEntity.FromModel(entity, model);
        entity.Id = id;
        await session.UpdateAsync(entity, token);
        await session.FlushAsync(token);
        session.Clear();
        return AppJsonDataEntity.ToModel(entity);
    }

    public async Task DeleteAsync(
        long id,
        CancellationToken token = default
    ) {
        var entity = await session.GetAsync<AppJsonDataEntity>(id, token);
        if (entity != null) {
            await session.DeleteAsync(entity, token);
            await session.FlushAsync(token);
            session.Clear();
        }
    }

    public async Task<bool> ExistAsync(long id, CancellationToken token = default) {
        return await session.Query<AppJsonDataEntity>()
            .AnyAsync(x => x.Id == id, token);
    }

}
