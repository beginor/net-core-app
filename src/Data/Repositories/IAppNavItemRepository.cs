using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Beginor.AppFx.Core;
using Beginor.NetCoreApp.Models;

namespace Beginor.NetCoreApp.Data.Repositories;

/// <summary>导航节点（菜单）仓储接口</summary>
public partial interface IAppNavItemRepository : IDisposable {

    Task<PaginatedResponseModel<AppNavItemModel>> SearchAsync(
        AppNavItemSearchModel model,
        CancellationToken token = default
    );

    Task<AppNavItemModel> SaveAsync(
        AppNavItemModel model,
        ClaimsPrincipal user,
        CancellationToken token = default
    );

    Task<AppNavItemModel> UpdateAsync(
        long id,
        AppNavItemModel model,
        ClaimsPrincipal user,
        CancellationToken token = default
    );

    Task DeleteAsync(
        long id,
        ClaimsPrincipal user,
        CancellationToken token = default
    );

    Task<MenuNodeModel> GetMenuAsync(
        string[] roles,
        CancellationToken token = default
    );

    Task<AppNavItemModel?> GetByIdAsync(
        long id,
        CancellationToken token = default
    );

    Task<bool> ExistAsync(
        long id,
        CancellationToken token = default
    );

}
