using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Beginor.AppFx.Core;
using Beginor.NetCoreApp.Models;

namespace Beginor.NetCoreApp.Data.Repositories;

/// <summary>系统权限仓储接口</summary>
public partial interface IAppPrivilegeRepository : IDisposable {

    /// <summary>返回权限表的所有模块</summary>
    Task<IList<string>> GetModulesAsync(CancellationToken token = default);

    /// <summary>系统权限搜索，返回分页结果。</summary>
    Task<PaginatedResponseModel<AppPrivilegeModel>> SearchAsync(
        AppPrivilegeSearchModel model,
        CancellationToken token = default
    );

    /// <summary>同步必须的权限</summary>
    Task SyncRequiredAsync(IEnumerable<string> names, CancellationToken token = default);

    Task<IList<AppPrivilegeModel>> GetByNamesAsync(IList<string> names, CancellationToken token = default);

    Task<AppPrivilegeModel> SaveAsync(AppPrivilegeModel model, CancellationToken token = default);

    Task<AppPrivilegeModel?> GetByIdAsync(long id, CancellationToken token = default);

    Task<AppPrivilegeModel> UpdateAsync(long id, AppPrivilegeModel model, CancellationToken token = default);

    Task DeleteAsync(long id, CancellationToken token = default);

    Task<bool> ExistAsync(long id, CancellationToken token = default);

    Task<IList<AppPrivilegeModel>> GetAllAsync(CancellationToken token = default);

    Task<long> CountAllAsync(CancellationToken token = default);

}
