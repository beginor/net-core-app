using System;
using System.Threading;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Beginor.AppFx.Api;
using Beginor.AppFx.Core;
using NHibernate.AspNetCore.Identity;
using Beginor.NetCoreApp.Common;
using Beginor.NetCoreApp.Data.Entities;
using Beginor.NetCoreApp.Data.Repositories;
using Beginor.NetCoreApp.Models;

namespace Beginor.NetCoreApp.Api.Controllers;

/// <summary>角色 API</summary>
[Route("api/roles")]
[ApiController]
public class RolesController(
    ILogger<RolesController> logger,
    RoleManager<AppRoleEntity> roleMgr,
    UserManager<AppUserEntity> userMgr,
    IIdentityRepository identityRepo,
    IAppOrganizeUnitRepository orgUnitRepo,
    IAppPrivilegeRepository privilegeRepo
) : Controller {

    protected override void Dispose(bool disposing) {
        if (disposing) {
            // disable managed resource here;
        }
        base.Dispose(disposing);
    }

    /// <summary>创建角色</summary>
    /// <response code="200">创建角色成功并返回角色信息</response>
    /// <response code="400">创建角色失败并返回错误信息</response>
    /// <response code="500">服务器内部错误</response>
    [HttpPost("")]
    [Authorize("app_roles.create")]
    public async Task<ActionResult<ResponseModel<AppRoleModel>>> Create(
        [FromBody]AppRoleModel model,
        CancellationToken token = default
    ) {
        try {
            if (await roleMgr.RoleExistsAsync(model.Name!)) {
                return BadRequest($"Role already {model.Name} exists!");
            }
            var role = AppRoleEntity.FromModel(model);
            var result = await roleMgr.CreateAsync(role);
            if (result.Succeeded) {
                return new ResponseModel<AppRoleModel> { Data = role.ToModel() };
            }
            return BadRequest(result.GetErrorsString());
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not create role with {model.ToJson()} .");
            return this.InternalServerError(ex);
        }
    }

    /// <summary>删除指定的角色</summary>
    /// <response code="204">删除角色成功</response>
    /// <response code="400">删除角色出错并返回错误信息</response>
    /// <response code="500">服务器内部错误</response>
    [HttpDelete("{id:long}")]
    [ProducesResponseType(204)]
    [Authorize("app_roles.delete")]
    public async Task<ActionResult> Delete(long id, CancellationToken token = default) {
        try {
            var role = await roleMgr.FindByIdAsync(id.ToString());
            if (role == null) {
                return NoContent();
            }
            var result = await roleMgr.DeleteAsync(role);
            if (result.Succeeded) {
                return NoContent();
            }
            return BadRequest(result.GetErrorsString());
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not delete role by id {id}");
            return this.InternalServerError(ex);
        }
    }

    /// <summary>获取角色列表</summary>
    /// <response code="200">获取成功并返回角色列表。</response>
    /// <response code="500">服务器内部错误。</response>
    [HttpGet("")]
    [Authorize("app_roles.read")]
    public async Task<ActionResult<PaginatedResponseModel<AppRoleModel>>> GetAll(
        [FromQuery]AppRoleSearchModel model,
        CancellationToken token = default
    ) {
        try {
            var currUser = await userMgr.FindByNameAsync(User.Identity!.Name!);
            if (currUser == null) {
                return Forbid();
            }
            var userUnitIds = currUser.OrganizeUnits.Select(x => x.Id).ToArray();
            var unitIds = userUnitIds;
            if (model.OrganizeUnitId.HasValue) {
                var unitId = model.OrganizeUnitId.Value;
                var canView = await orgUnitRepo.CanViewOrganizeUnitAsync(userUnitIds, unitId, token);
                if (!canView) {
                    return BadRequest($"Can not view organize unit {unitId}");
                }
                unitIds = new[] { unitId };
            }
            var units = await orgUnitRepo.GetEntitiesByIdsAsync(unitIds, token);
            model.OrganizeUnitCodes = units.Select(x => x.Code ?? string.Empty).ToArray();
            var data = await identityRepo.SearchAsync(model, token);
            var result = new PaginatedResponseModel<AppRoleModel> {
                Skip = model.Skip,
                Take = model.Take,
                Total = data.Count,
                Data = data
            };
            return result;
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not search roles with {model.ToJson()}");
            return this.InternalServerError(ex);
        }
    }

    /// <summary>获取指定角色</summary>
    /// <response code="404">找不到指定的角色。</response>
    /// <response code="200">获取角色成功，返回角色信息。</response>
    /// <response code="500">服务器内部错误</response>
    [HttpGet("{id:long}")]
    [Authorize("app_roles.read_by_id")]
    public async Task<ActionResult<ResponseModel<AppRoleModel>>> GetById(
        long id,
        CancellationToken token = default
    ) {
        try {
            var role = await roleMgr.FindByIdAsync(id.ToString());
            if (role == null) {
                return NotFound();
            }
            var model = role.ToModel();
            return new ResponseModel<AppRoleModel> { Data = model };
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not get role by id {id}");
            return this.InternalServerError(ex);
        }
    }

    /// <summary>更新指定的角色</summary>
    /// <response code="200">更新成功并返回角色信息</response>
    /// <response code="400">更新角色出错并返回错误信息</response>
    /// <response code="404">指定的角色不存在</response>
    /// <response code="500">服务器内部错误</response>
    [HttpPut("{id:long}")]
    [Authorize("app_roles.update")]
    public async Task<ActionResult<ResponseModel<AppRoleModel>>> Update(
        [FromRoute]long id,
        [FromBody]AppRoleModel model,
        CancellationToken token = default
    ) {
        try {
            var role = await roleMgr.FindByIdAsync(id.ToString());
            if (role == null) {
                return NotFound();
            }
            role = AppRoleEntity.FromModel(model, role);
            var result = await roleMgr.UpdateAsync(role);
            if (result.Succeeded) {
                return new ResponseModel<AppRoleModel> { Data = role.ToModel() };
            }
            return BadRequest(result.GetErrorsString());
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not update role by id {id} with {model.ToJson()} .");
            return this.InternalServerError(ex);
        }
    }

    /// <summary>获取指定角色下的的用户</summary>
    /// <response code="200">获取成功，返回该角色的用户列表</response>
    /// <response code="404">指定的角色不存在</response>
    /// <response code="500">服务器内部错误</response>
    [HttpGet("{id:long}/users")]
    [Authorize("app_roles.read_users_in_role")]
    public async Task<ActionResult<ResponseModel<IList<AppUserModel>>>> GetUsersInRole(
        long id,
        CancellationToken token = default
    ) {
        try {
            var role = await roleMgr.FindByIdAsync(id.ToString());
            if (role == null) {
                return NotFound();
            }
            var users = await userMgr.GetUsersInRoleAsync(role.Name!);
            var models = users.Select(u => u.ToModel()).ToList();
            return new ResponseModel<IList<AppUserModel>> { Data = models };
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not get users in role {id}");
            return this.InternalServerError(ex);
        }
    }

    /// <summary>读取指定角色的权限</summary>
    /// <response code="200">获取成功，返回该角色的权限列表</response>
    /// <response code="404">指定的角色不存在</response>
    /// <response code="500">服务器内部错误</response>
    [HttpGet("{id:long}/privileges")]
    [Authorize("app_roles.read_role_privileges")]
    public async Task<ActionResult<ResponseModel<IList<string>>>> GetPrivilegesInRole(
        long id,
        CancellationToken token = default
    ) {
        try {
            var role = await roleMgr.FindByIdAsync(id.ToString());
            if (role == null) {
                return NotFound();
            }
            var claims = await roleMgr.GetClaimsAsync(role);
            var privileges = claims.Where(c => c.Type == AppClaimTypes.Privilege)
                .Select(c => c.Value)
                .ToList();
            return new ResponseModel<IList<string>> { Data = privileges };
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not get privileges in role {id} .");
            return this.InternalServerError(ex);
        }
    }

    /// <summary>添加权限至角色</summary>
    /// <response code="200">添加成功。</response>
    /// <response code="400">指定的权限在系统权限表中不存在</response>
    /// <response code="404">指定的角色不存在</response>
    /// <response code="500">服务器内部错误</response>
    [HttpPost("{id:long}/privileges/{privilege}")]
    [Authorize("app_roles.add_privilege_to_role")]
    public async Task<ActionResult> AddPrivilegeToRole(
        long id,
        string privilege,
        CancellationToken token = default
    ) {
        try {
            var role = await roleMgr.FindByIdAsync(id.ToString());
            if (role == null) {
                return NotFound();
            }
            // Validate against the system privilege catalog, not the current user's
            // own roles/privileges: the UI offers the full system privilege list here.
            var existing = await privilegeRepo.GetByNamesAsync([privilege], token);
            if (existing.Count == 0) {
                return BadRequest($"Privilege {privilege} does not exist!");
            }
            var claims = await roleMgr.GetClaimsAsync(role);
            if (!claims.Any(c => c.Type == AppClaimTypes.Privilege && c.Value == privilege)) {
                await roleMgr.AddClaimAsync(role, new Claim(AppClaimTypes.Privilege, privilege));
            }
            return Ok();
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not add privilege {privilege} to role {id} .");
            return this.InternalServerError(ex);
        }
    }

    /// <summary>删除角色的权限</summary>
    /// <response code="204">删除成功。</response>
    /// <response code="404">指定的角色不存在</response>
    /// <response code="500">服务器内部错误</response>
    [HttpDelete("{id:long}/privileges/{privilege}")]
    [Authorize("app_roles.remove_privilige_from_role")]
    [ProducesResponseType(204)]
    public async Task<ActionResult> RemovePrivilegeFromRole(
        long id,
        string privilege,
        CancellationToken token = default
    ) {
        try {
            var role = await roleMgr.FindByIdAsync(id.ToString());
            if (role == null) {
                return NotFound();
            }
            var claims = await roleMgr.GetClaimsAsync(role);
            var claim = claims.FirstOrDefault(c => c.Type == AppClaimTypes.Privilege && c.Value == privilege);
            if (claim != null) {
                await roleMgr.RemoveClaimAsync(role, claim);
            }
            return NoContent();
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not remove privilege {privilege} from role {id}.");
            return this.InternalServerError(ex);
        }
    }

}
