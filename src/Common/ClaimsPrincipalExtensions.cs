using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using Beginor.AppFx.Core;

namespace Beginor.NetCoreApp.Common;

public static class ClaimsPrincipalExtensions {

    public static long[] GetOrganizeUnitIds(this ClaimsPrincipal user) {
        if (!user.Identity!.IsAuthenticated) {
            throw new InvalidOperationException("User is not authenticated!");
        }
        var ids = new List<long>();
        foreach (var claim in user.FindAll(AppClaimTypes.OrganizeUnitId)) {
            if (long.TryParse(claim.Value, out var organizeUnitId)) {
                ids.Add(organizeUnitId);
            }
        }
        return ids.ToArray();
    }

    public static string[] GetOrganizeUnitCodes(this ClaimsPrincipal user) {
        if (!user.Identity!.IsAuthenticated) {
            throw new InvalidOperationException("User is not authenticated!");
        }
        return user.FindAll(AppClaimTypes.OrganizeUnitCode)
            .Select(c => c.Value)
            .ToArray();
    }

    public static string GetUserName(this ClaimsPrincipal user) {
        if (!user.Identity!.IsAuthenticated) {
            throw new InvalidOperationException("User is not authenticated!");
        }
        return user.Identity!.Name!;
    }

    public static string[] GetRoles(this ClaimsPrincipal user) {
        return user.FindAll(ClaimTypes.Role).Select(c => c.Value).ToArray();
    }

    public static bool IsInRole(this ClaimsPrincipal user, string role) {
        var claim = user.FindFirst(c => c.Type == ClaimTypes.Role && c.Value.EqualsOrdinalIgnoreCase(role));
        return claim != null;
    }

}
