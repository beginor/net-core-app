using System;
using System.Threading;
using System.Threading.Tasks;
using Beginor.AppFx.Core;
using Beginor.NetCoreApp.Data.Entities;
using Beginor.NetCoreApp.Models;

namespace Beginor.NetCoreApp.Data.Repositories;

/// <summary>用户凭证 仓储接口</summary>
public partial interface IAppUserTokenRepository : IDisposable {

    /// <summary>搜索 用户凭证 ，返回分页结果。</summary>
    Task<PaginatedResponseModel<AppUserTokenModel>> SearchAsync(
        AppUserTokenSearchModel model, string userId = "",
        CancellationToken token = default
    );

    Task<AppUserTokenEntity?> GetTokenByValueAsync(string tokenValue, CancellationToken token = default);

    Task<AppUserTokenModel?> GetTokenForUserAsync(long id, string userId, CancellationToken token = default);

    Task SaveTokenForUserAsync(AppUserTokenModel model, AppUserEntity user, CancellationToken token = default);

    Task<bool> ExistsAsync(long id, string userId, CancellationToken token = default);

    Task UpdateTokenForUserAsync(long id, AppUserTokenModel model, AppUserEntity user, CancellationToken token = default);

    Task DeleteTokenForUserAsync(long id, string userId, CancellationToken token = default);

    Task SaveAsync(AppUserTokenModel model, CancellationToken token = default);

    Task DeleteAsync(long id, CancellationToken token = default);

    Task<AppUserTokenModel?> GetByIdAsync(long id, CancellationToken token = default);

    Task UpdateAsync(long id, AppUserTokenModel model, CancellationToken token = default);

    Task<bool> ExistAsync(long id, CancellationToken token = default);

}
