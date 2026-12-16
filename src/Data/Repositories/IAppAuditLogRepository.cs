using System;
using System.Threading;
using System.Threading.Tasks;
using Beginor.AppFx.Core;
using Beginor.NetCoreApp.Models;

namespace Beginor.NetCoreApp.Data.Repositories;

/// <summary>审计日志仓储接口</summary>
public partial interface IAppAuditLogRepository : IDisposable {

    Task<PaginatedResponseModel<AppAuditLogModel>> SearchAsync(
        AppAuditLogSearchModel model,
        CancellationToken token = default
    );

    Task<AppAuditLogModel> SaveAsync(AppAuditLogModel model, CancellationToken token = default);

    Task<AppAuditLogModel?> GetByIdAsync(long id, CancellationToken token = default);

    Task<PaginatedResponseModel<AppAuditLogTrafficStatModel>> StatTrafficAsync(DateTime startDate, DateTime endDate, CancellationToken token = default);

    Task<PaginatedResponseModel<AppAuditLogStatusStatModel>> StatStatusAsync(DateTime startDate, DateTime endDate, CancellationToken token = default);

    Task<PaginatedResponseModel<AppAuditLogDurationStatModel>> StatDurationAsync(DateTime startDate, DateTime endDate, CancellationToken token = default);

    Task<PaginatedResponseModel<AppAuditLogUserStatModel>> StatUserAsync(DateTime startDate, DateTime endDate, CancellationToken token = default);
    
    Task<PaginatedResponseModel<AppAuditLogIpStatModel>> StatIpAsync(DateTime startDate, DateTime endDate, CancellationToken token = default);
}
