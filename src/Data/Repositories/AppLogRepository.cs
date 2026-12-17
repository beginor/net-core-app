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

/// <summary>应用程序日志仓储实现</summary>
public partial class AppLogRepository(
    ISession session
) : Disposable, IAppLogRepository {

    /// <summary>搜索 应用程序日志 ，返回分页结果。</summary>
    public async Task<PaginatedResponseModel<AppLogModel>> SearchAsync(
        AppLogSearchModel model,
        CancellationToken token = default
    ) {
        var startDate = model.StartDate.GetValueOrDefault(DateTime.Today);
        var endDate = model.EndDate.GetValueOrDefault(DateTime.Today).AddDays(1);
        var query = session.Query<AppLogEntity>().Where(
            log => log.CreatedAt >= startDate && log.CreatedAt < endDate
        );
        if (model.Level.IsNotNullOrEmpty()) {
            var level = model.Level!.ToUpperInvariant();
            query = query.Where(log => log.Level == level);
        }
        var total = await query.LongCountAsync(token);
        var data = await query.Select(log => new AppLogEntity {
            Id = log.Id,
            CreatedAt = log.CreatedAt,
            Thread = log.Thread,
            Logger = log.Logger,
            Level = log.Level,
            Message = log.Message,
            Exception = string.Empty
        }).OrderByDescending(e => e.Id)
            .Skip(model.Skip).Take(model.Take)
            .ToListAsync(token);
        return new PaginatedResponseModel<AppLogModel> {
            Total = total,
            Data = data.Select(AppLogEntity.ToModel).ToList(),
            Skip = model.Skip,
            Take = model.Take
        };
    }

    public async Task<AppLogModel?> GetByIdAsync(long id, CancellationToken token = default) {
        var entity = await session.GetAsync<AppLogEntity>(id, token);
        return entity == null ? null : AppLogEntity.ToModel(entity);
    }
}
