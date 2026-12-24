using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Beginor.AppFx.Core;
using Beginor.NetCoreApp.Data.Entities;
using Beginor.NetCoreApp.Models;

namespace Beginor.NetCoreApp.Data.Repositories;

/// <summary>组织单元 仓储接口</summary>
public partial interface IAppOrganizeUnitRepository : IDisposable {

    /// <summary>搜索 组织单元 ，返回分页结果。</summary>
    Task<PaginatedResponseModel<AppOrganizeUnitModel>> SearchAsync(AppOrganizeUnitSearchModel model, ClaimsPrincipal user, CancellationToken token = default);

    Task<AppOrganizeUnitEntity> GetDefaultAsync(CancellationToken token = default);

    Task<AppOrganizeUnitModel> GetByIdAsync(long id, ClaimsPrincipal user, CancellationToken token = default);

    Task<AppOrganizeUnitEntity> GetEntityByIdAsync(long unitId, ClaimsPrincipal user, CancellationToken token = default);

    Task<AppOrganizeUnitModel> SaveAsync(AppOrganizeUnitModel model, ClaimsPrincipal user, CancellationToken token = default);

    Task<AppOrganizeUnitModel> UpdateAsync(long id, AppOrganizeUnitModel model, ClaimsPrincipal user, CancellationToken token = default);

    Task DeleteAsync(long id, ClaimsPrincipal user, CancellationToken token = default);

    Task<IList<AppOrganizeUnitModel>> QueryPathAsync(long unitId, CancellationToken token = default);

    Task<bool> CanViewOrganizeUnitAsync(long userUnitId, long unitId, CancellationToken token = default);

    Task<bool> CanViewOrganizeUnitAsync(IEnumerable<long> userUnitIds, long unitId, CancellationToken token = default);

    Task<long[]> QuerySubtreeIdsAsync(IEnumerable<long> unitIds, CancellationToken token = default);

    Task<IList<AppOrganizeUnitEntity>> GetEntitiesByIdsAsync(IEnumerable<long> unitIds, CancellationToken token = default);

    Task CheckOrganizeUnitAsync(AppOrganizeUnitEntity unit, ClaimsPrincipal user, CancellationToken token = default);

}
