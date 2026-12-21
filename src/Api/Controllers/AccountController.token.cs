using System;
using System.Threading;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NHibernate.Linq;
using Beginor.AppFx.Api;
using Beginor.AppFx.Core;
using Beginor.NetCoreApp.Api.Authorization;
using Beginor.NetCoreApp.Common;
using Beginor.NetCoreApp.Models;

namespace Beginor.NetCoreApp.Api.Controllers;

partial class AccountController {

    /// <summary>获取全部用户的访问凭证</summary>
    [HttpGet("tokens")]
    [Authorize()]
    public async Task<ActionResult<PaginatedResponseModel<AppUserTokenModel>>> Search(
        [FromQuery]AppUserTokenSearchModel model,
        CancellationToken token = default
    ) {
        try {
            var models = await userTokenRepo.SearchAsync(model, User, token);
            return models;
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not get all tokens for user {User.Identity!.Name} .");
            return this.InternalServerError(ex);
        }
    }

    /// <summary>获取指定的用户凭证</summary>
    [HttpGet("tokens/{id:long}")]
    [Authorize]
    public async Task<ActionResult<ResponseModel<AppUserTokenModel>>> GetById([FromRoute]long id, CancellationToken token = default) {
        try {
            var model = await userTokenRepo.GetTokenForUserAsync(id, User, token);
            if (model == null) {
                return NotFound();
            }
            return new ResponseModel<AppUserTokenModel> { Data = model };
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not get token {id} for user {User.Identity!.Name} .");
            return this.InternalServerError(ex);
        }
    }

    /// <summary>新建用户凭证</summary>
    [HttpPost("tokens")]
    [Authorize]
    public async Task<ActionResult<ResponseModel<AppUserTokenModel>>> Save(
        [FromBody]AppUserTokenModel model,
        CancellationToken token = default
    ) {
        try {
            if (!await IsTokenAccessValidAsync(model, token)) {
                return Forbid();
            }
            await userTokenRepo.SaveTokenForUserAsync(model, User, token);
            return new ResponseModel<AppUserTokenModel> { Data = model };
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not save token {model.ToJson()} to for user {User.Identity!.Name} .");
            return this.InternalServerError(ex);
        }
    }

    /// <summary>更新用户凭证</summary>
    [HttpPut("tokens/{id:long}")]
    [Authorize]
    public async Task<ActionResult<ResponseModel<AppUserTokenModel>>> Update(
        [FromRoute]long id,
        [FromBody]AppUserTokenModel model,
        CancellationToken token = default
    ) {
        try {
            var exists = await userTokenRepo.ExistsAsync(id, User, token);
            if (!exists) {
                return NotFound();
            }
            if (!await IsTokenAccessValidAsync(model, token)) {
                return Forbid();
            }
            await userTokenRepo.UpdateTokenForUserAsync(id, model, User, token);
            return new ResponseModel<AppUserTokenModel> { Data = model };
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not update token by id {id} with {model.ToJson()} for user {User.Identity!.Name} .");
            return this.InternalServerError(ex);
        }
    }

    private async Task<bool> IsTokenAccessValidAsync(
        AppUserTokenModel model,
        CancellationToken token
    ) {
        return await AppUserTokenAccessValidator.IsTokenAccessValidAsync(
            User.GetUserId()!,
            model.Roles,
            model.Privileges,
            userMgr,
            roleMgr,
            cache,
            token
        );
    }

    /// <summary>删除用户凭证</summary>
    [HttpDelete("tokens/{id:long}")]
    [ProducesResponseType(204)]
    [Authorize]
    public async Task<ActionResult> Delete(long id, CancellationToken token = default) {
        try {
            await userTokenRepo.DeleteTokenForUserAsync(id, User, token);
            return NoContent();
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not delete app_user_tokens by id {id} .");
            return this.InternalServerError(ex);
        }
    }

    /// <summary>生成新的凭证值</summary>
    [HttpPost("new-token-value")]
    [Authorize]
    public ActionResult<ResponseModel<string>> NewTokenValue() {
        return new ResponseModel<string> { Data = Guid.NewGuid().ToString("N") };
    }

    /// <summary>获取用户的角色和权限</summary>
    [HttpGet("roles-and-privileges")]
    [Authorize]
    public async Task<ActionResult<ResponseModel<Dictionary<string, object>>>> GetRolesAndPrivileges(CancellationToken token = default) {
        var userId = User.GetUserId();
        var user = await userMgr.FindByIdAsync(userId!);
        if (user == null) {
            return Forbid();
        }
        var userRoleNames = await userMgr.GetRolesAsync(user);
        var userRoles = await roleMgr.Roles
            .Where(role => userRoleNames.Contains(role.Name!))
            .ToListAsync(token);
        var userPrivilegeNames = new List<string>();
        var rolesWithPrivileges = new List<AppRoleWithPrivilegesModel>();
        foreach (var role in userRoles) {
            var roleClaims = await roleMgr.GetClaimsAsync(role);
            var rolePrivilegeNames = roleClaims.Where(claim => claim.Type == AppClaimTypes.Privilege)
                .Select(claim => claim.Value);
            userPrivilegeNames.AddRange(rolePrivilegeNames);
            rolesWithPrivileges.Add(
                new AppRoleWithPrivilegesModel {
                    Id = role.Id,
                    Name = role.Name,
                    Description = role.Description,
                    Privileges = rolePrivilegeNames.ToArray()
                }
            );
        }
        var userPrivileges = await privilegeRepo.GetByNamesAsync(userPrivilegeNames, token);
        var result = new Dictionary<string, object> {
            ["roles"] = rolesWithPrivileges,
            ["privileges"] = userPrivileges
        };
        return new ResponseModel<Dictionary<string, object>> { Data = result };
    }
}
