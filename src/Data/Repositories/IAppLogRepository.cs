using System;
using System.Threading;
using System.Threading.Tasks;
using Beginor.AppFx.Core;
using Beginor.NetCoreApp.Models;

namespace Beginor.NetCoreApp.Data.Repositories;

/// <summary>应用程序日志 仓储接口</summary>
public partial interface IAppLogRepository : IDisposable {
    /// <summary>搜索 应用程序日志 ，返回分页结果。</summary>
    Task<PaginatedResponseModel<AppLogModel>> SearchAsync(
        AppLogSearchModel model,
        CancellationToken token = default
    );

    Task<AppLogModel?> GetByIdAsync(long id, CancellationToken token = default);
}
