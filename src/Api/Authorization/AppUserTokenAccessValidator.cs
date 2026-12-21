using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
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
        CancellationToken token = default
    ) {
        if (string.IsNullOrEmpty(userId)) {
            return false;
        }
        var user = await userMgr.FindByIdAsync(userId);
        if (user == null) {
            return false;
        }
        var roleNames = await userMgr.GetRolesAsync(user);
        var allowedRoles = roleNames.ToHashSet(StringComparer.Ordinal);
        var requestedRoles = roles?.ToArray() ?? Array.Empty<string>();
        if (requestedRoles.Except(allowedRoles).Any()) {
            return false;
        }
        var requestedPrivileges = privileges?.ToArray() ?? Array.Empty<string>();
        if (requestedPrivileges.Length == 0) {
            return true;
        }
        var userRoles = await roleMgr.Roles
            .Where(role => roleNames.Contains(role.Name!))
            .ToListAsync(token);
        var allowedPrivileges = new HashSet<string>(StringComparer.Ordinal);
        foreach (var role in userRoles) {
            var claims = await roleMgr.GetClaimsAsync(role);
            allowedPrivileges.UnionWith(
                claims.Where(claim => claim.Type == AppClaimTypes.Privilege)
                    .Select(claim => claim.Value)
            );
        }
        return !requestedPrivileges.Except(allowedPrivileges).Any();
    }

}
