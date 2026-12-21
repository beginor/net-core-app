using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Distributed;
using NHibernate.Linq;
using Beginor.NetCoreApp.Common;
using Beginor.NetCoreApp.Data.Entities;

namespace Beginor.NetCoreApp.Api.Authorization;

public static class AppUserTokenAccessValidator {

    public static async Task<bool> IsTokenAccessValidAsync(
        string userId,
        IEnumerable<string>? roles,
        IEnumerable<string>? privileges,
        UserManager<AppUserEntity> userMgr,
        RoleManager<AppRoleEntity> roleMgr,
        IDistributedCache cache,
        CancellationToken token = default
    ) {
        if (string.IsNullOrEmpty(userId)) {
            return false;
        }
        // Prefer the user claims cache populated at login to avoid DB queries on every request;
        var cachedClaims = await cache.GetUserClaimsAsync(userId, token);
        HashSet<string> allowedRoles;
        HashSet<string> allowedPrivileges;
        if (cachedClaims.Length > 0) {
            allowedRoles = cachedClaims
                .Where(claim => claim.Type == ClaimTypes.Role)
                .Select(claim => claim.Value)
                .ToHashSet(StringComparer.Ordinal);
            allowedPrivileges = cachedClaims
                .Where(claim => claim.Type == AppClaimTypes.Privilege)
                .Select(claim => claim.Value)
                .ToHashSet(StringComparer.Ordinal);
        }
        else {
            var user = await userMgr.FindByIdAsync(userId);
            if (user == null) {
                return false;
            }
            var roleNames = await userMgr.GetRolesAsync(user);
            allowedRoles = roleNames.ToHashSet(StringComparer.Ordinal);
            var userRoles = await roleMgr.Roles
                .Where(role => roleNames.Contains(role.Name!))
                .ToListAsync(token);
            allowedPrivileges = new HashSet<string>(StringComparer.Ordinal);
            foreach (var role in userRoles) {
                var claims = await roleMgr.GetClaimsAsync(role);
                allowedPrivileges.UnionWith(
                    claims.Where(claim => claim.Type == AppClaimTypes.Privilege)
                        .Select(claim => claim.Value)
                );
            }
        }
        var requestedRoles = roles?.ToArray() ?? Array.Empty<string>();
        if (requestedRoles.Except(allowedRoles).Any()) {
            return false;
        }
        var requestedPrivileges = privileges?.ToArray() ?? Array.Empty<string>();
        return !requestedPrivileges.Except(allowedPrivileges).Any();
    }

}
