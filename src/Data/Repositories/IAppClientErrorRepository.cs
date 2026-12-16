using System;
using System.Threading;
using System.Threading.Tasks;
using Beginor.AppFx.Core;
using Beginor.NetCoreApp.Models;

namespace Beginor.NetCoreApp.Data.Repositories;

/// <summary>程序客户端错误记录 仓储接口</summary>
public partial interface IAppClientErrorRepository : IDisposable {

    /// <summary>搜索 程序客户端错误记录 ，返回分页结果。</summary>
    Task<PaginatedResponseModel<AppClientErrorModel>> SearchAsync(
        AppClientErrorSearchModel model,
        CancellationToken token = default
    );

    Task<AppClientErrorModel> SaveAsync(AppClientErrorModel model, CancellationToken token = default);

    Task DeleteAsync(long id, CancellationToken token = default);

    Task<AppClientErrorModel?> GetByIdAsync(long id, CancellationToken token = default);

    Task<AppClientErrorModel> UpdateAsync(long id, AppClientErrorModel model, CancellationToken token = default);

    Task<bool> ExistAsync(long id, CancellationToken token = default);

}
