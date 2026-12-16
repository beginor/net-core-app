using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Beginor.AppFx.Core;
using Beginor.NetCoreApp.Models;

namespace Beginor.NetCoreApp.Data.Repositories;

/// <summary>应用存储 仓储接口</summary>
public partial interface IAppStorageRepository : IDisposable {

    /// <summary>搜索 应用存储 ，返回分页结果。</summary>
    Task<PaginatedResponseModel<AppStorageModel>> SearchAsync(
        AppStorageSearchModel model,
        CancellationToken token = default
    );

    Task<AppStorageBrowseModel?> GetFolderContentAsync(AppStorageBrowseModel model, CancellationToken token = default);

    Task<Stream?> GetFileContentAsync(string alias, string path, CancellationToken token = default);

    Task<string> GetPhysicalPathAsync(string fullPath, CancellationToken token = default);

    Task<AppStorageModel> SaveAsync(AppStorageModel model, CancellationToken token = default);

    Task DeleteAsync(long id, CancellationToken token = default);

    Task<AppStorageModel?> GetByIdAsync(long id, CancellationToken token = default);

    Task<AppStorageModel> UpdateAsync(long id, AppStorageModel model, CancellationToken token = default);

    Task<bool> ExistAsync(long id, CancellationToken token = default);

}
