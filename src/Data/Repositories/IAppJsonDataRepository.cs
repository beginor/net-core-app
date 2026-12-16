using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Beginor.AppFx.Core;
using Beginor.NetCoreApp.Data.Entities;
using Beginor.NetCoreApp.Models;

namespace Beginor.NetCoreApp.Data.Repositories;

/// <summary>json 数据 仓储接口</summary>
public partial interface IAppJsonDataRepository : IDisposable {

    /// <summary>搜索 json 数据 ，返回分页结果。</summary>
    Task<PaginatedResponseModel<AppJsonDataModel>> SearchAsync(
        AppJsonDataSearchModel model,
        CancellationToken token = default
    );

    Task<AppJsonDataEntity?> GetByBusinessIdAsync(long businessId, CancellationToken token = default);

    Task<AppJsonDataModel> SaveAsync(AppJsonDataModel model, CancellationToken token = default);

    Task<AppJsonDataModel?> GetByIdAsync(long id, CancellationToken token = default);

    Task<AppJsonDataModel> UpdateAsync(long id, AppJsonDataModel model, CancellationToken token = default);

    Task DeleteAsync(long id, CancellationToken token = default);

    Task<bool> ExistAsync(long id, CancellationToken token = default);

}
