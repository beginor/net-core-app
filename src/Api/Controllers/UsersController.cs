using System;
using System.Threading;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Beginor.AppFx.Api;
using Beginor.AppFx.Core;
using Beginor.NetCoreApp.Common;
using NHibernate.AspNetCore.Identity;
using NHibernate.Linq;
using Beginor.NetCoreApp.Data.Entities;
using Beginor.NetCoreApp.Data.Repositories;
using Beginor.NetCoreApp.Models;

namespace Beginor.NetCoreApp.Api.Controllers;

/// <summary>用户 API</summary>
[Route("api/users")]
[ApiController]
public class UsersController(
    ILogger<UsersController> logger,
    UserManager<AppUserEntity> userMgr,
    RoleManager<AppRoleEntity> roleMgr,
    IAppOrganizeUnitRepository orgUnitRepo
) : Controller {

    protected override void Dispose(bool disposing) {
        if (disposing) {
            // disable managed resource here;
        }
        base.Dispose(disposing);
    }

    /// <summary>创建用户</summary>
    /// <response code="200">创建用户成功</response>
    /// <response code="400">创建用户出错</response>
    /// <response code="500">服务器内部错误</response>
    [HttpPost("")]
    [Authorize("app_users.create")]
    public async Task<ActionResult<ResponseModel<AppUserModel>>> Create(
        [FromBody]AppUserModel model,
        CancellationToken token = default
    ) {
        try {
            var user = await userMgr.FindByNameAsync(model.UserName!);
            if (user != null) {
                return BadRequest($"User with {model.UserName} exists!");
            }
            user = await userMgr.FindByEmailAsync(model.Email!);
            if (user != null) {
                return BadRequest($"User with {model.Email} exists!");
            }
            // validate organize units before creating the user;
            if (!TryParseOrganizeUnitIds(model.OrganizeUnits, out var unitIds)) {
                return BadRequest("Invalid organize unit id!");
            }
            var units = await orgUnitRepo.GetEntitiesByIdsAsync(unitIds, token);
            if (units.Count != unitIds.Length) {
                return BadRequest("Some organize units do not exist!");
            }
            user = AppUserEntity.FromModel(model);
            var result = await userMgr.CreateAsync(user);
            if (!result.Succeeded) {
                return BadRequest(result.GetErrorsString());
            }
            // assign organize units to new created user;
            if (units.Count > 0) {
                foreach (var unit in units) {
                    user.OrganizeUnits.Add(unit);
                }
                result = await userMgr.UpdateAsync(user);
                if (!result.Succeeded) {
                    // roll back the created user so a failed request leaves no partial user;
                    await userMgr.DeleteAsync(user);
                    return BadRequest(result.GetErrorsString());
                }
            }
            // add default roles to new created user;
            var defaultRoles = await roleMgr.Roles
                .Where(r => r.IsDefault == true)
                .Select(r => r.Name!)
                .ToListAsync(token);
            result = await userMgr.AddToRolesAsync(user, defaultRoles);
            if (!result.Succeeded) {
                return BadRequest(result.GetErrorsString());
            }
            return new ResponseModel<AppUserModel> { Data = user.ToModel() };
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not create user with {model.ToJson()}");
            return this.InternalServerError(ex);
        }
    }

    /// <summary>删除指定的用户</summary>
    /// <response code="204">删除用户成功</response>
    /// <response code="400">删除用户出错</response>
    /// <response code="500">服务器内部错误</response>
    [HttpDelete("{id:long}")]
    [ProducesResponseType(204)]
    [Authorize("app_users.delete")]
    public async Task<ActionResult> Delete(long id, CancellationToken token = default) {
        try {
            var user = await userMgr.FindByIdAsync(id.ToString());
            if (user == null) {
                return NoContent();
            }
            var result = await userMgr.DeleteAsync(user);
            if (result.Succeeded) {
                return NoContent();
            }
            return BadRequest(result.GetErrorsString());
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not delete user by id {id} .");
            return this.InternalServerError(ex);
        }
    }

    /// <summary>获取用户列表</summary>
    /// <response code="200">获取成功并返回用户列表。</response>
    /// <response code="500">服务器内部错误。</response>
    [HttpGet("")]
    [Authorize("app_users.read")]
    public async Task<ActionResult<PaginatedResponseModel<AppUserModel>>> GetAll(
        [FromQuery]UserSearchRequestModel model,
        CancellationToken token = default
    ) {
        try {
            IQueryable<AppUserEntity> query;
            if (string.IsNullOrEmpty(model.RoleName)) {
                query = userMgr.Users;
            }
            else {
                var usersInRole = await userMgr.GetUsersInRoleAsync(model.RoleName);
                query = usersInRole.AsQueryable();
            }
            if (model.UserName.IsNotNullOrEmpty()) {
                query = query.Where(u => u.UserName!.Contains(model.UserName!));
            }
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
            var subtreeIds = await orgUnitRepo.QuerySubtreeIdsAsync(unitIds, token);
            if (subtreeIds.Length == 0) {
                return new PaginatedResponseModel<AppUserModel> {
                    Skip = model.Skip,
                    Take = model.Take,
                    Total = 0,
                    Data = new List<AppUserModel>()
                };
            }
            query = query.Where(u => u.OrganizeUnits.Any(ou => subtreeIds.Contains(ou.Id)));
            var total = query.LongCount();
            if (model.SortBy != null) {
                var sortInfo = model.SortBy.Split(
                    ':',
                    StringSplitOptions.RemoveEmptyEntries
                );
                if (sortInfo.Length < 2) {
                    return BadRequest($"Invalid sort by {model.SortBy}");
                }
                if (typeof(AppUserEntity).GetProperty(sortInfo[0]) == null) {
                    return BadRequest($"Invalid sort field {sortInfo[0]}");
                }
                var isAsc = sortInfo[1].Equals(
                    "ASC",
                    StringComparison.OrdinalIgnoreCase
                );
                query = query.AddOrderBy(sortInfo[0], isAsc);
            }

            var data = query.Skip(model.Skip).Take(model.Take).ToList();
            var models = data.Select(u => u.ToModel()).ToList();
            var result = new PaginatedResponseModel<AppUserModel> {
                Skip = model.Skip,
                Take = model.Take,
                Total = total,
                Data = models
            };
            return result;
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not search user with {model.ToJson()} .");
            return this.InternalServerError(ex);
        }
    }

    /// <summary>获取指定用户</summary>
    /// <response code="404">找不到指定的用户。</response>
    /// <response code="200">获取用户成功，返回用户信息。</response>
    /// <response code="500">服务器内部错误</response>
    [HttpGet("{id:long}")]
    [Authorize("app_users.read_by_id")]
    public async Task<ActionResult<ResponseModel<AppUserModel>>> GetById(long id, CancellationToken token = default) {
        try {
            var user = await userMgr.FindByIdAsync(id.ToString());
            if (user == null) {
                return NotFound();
            }
            var model = user.ToModel();
            return new ResponseModel<AppUserModel> { Data = model };
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not get user with id {id}");
            return this.InternalServerError(ex);
        }
    }

    /// <summary>更新指定的用户</summary>
    /// <response code="200">更新成功并返回用户信息</response>
    /// <response code="400">更新用户出错并返回用户信息</response>
    /// <response code="404">指定的用户不存在</response>
    /// <response code="500">服务器内部错误</response>
    [HttpPut("{id:long}")]
    [Authorize("app_users.update")]
    public async Task<ActionResult<ResponseModel<AppUserModel>>> Update(
        [FromRoute]long id,
        [FromBody]AppUserModel model,
        CancellationToken token = default
    ) {
        try {
            var user = await userMgr.FindByIdAsync(id.ToString());
            if (user == null) {
                return NotFound();
            }
            // organize units can only be changed by callers with app_users.update privilege,
            // so self-service updates via account/user can not escalate their own units;
            if (model.OrganizeUnits != null && User?.HasClaim(AppClaimTypes.Privilege, "app_users.update") == true) {
                if (!TryParseOrganizeUnitIds(model.OrganizeUnits, out var unitIds)) {
                    return BadRequest("Invalid organize unit id!");
                }
                var units = await orgUnitRepo.GetEntitiesByIdsAsync(unitIds, token);
                if (units.Count != unitIds.Length) {
                    return BadRequest("Some organize units do not exist!");
                }
                user.OrganizeUnits.Clear();
                foreach (var unit in units) {
                    user.OrganizeUnits.Add(unit);
                }
            }
            user = AppUserEntity.FromModel(model, user);
            var result = await userMgr.UpdateAsync(user);
            if (result.Succeeded) {
                return new ResponseModel<AppUserModel> { Data = user.ToModel() };
            }
            return BadRequest(result.GetErrorsString());
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not update user by id {id} with {model.ToJson()}");
            return this.InternalServerError(ex);
        }
    }

    /// <summary>
    /// 重置密码
    /// </summary>
    /// <param name="id">用户id</param>
    /// <param name="model">密码模型</param>
    /// <param name="token">取消标记</param>
    /// <response code="200">更新密码成功。</response>
    /// <response code="404">用户不存在。</response>
    /// <response code="400">重置密码出错并返回信息。</response>
    /// <response code="500">服务器内部错误。</response>
    // POST api/users/{id:long}/reset-pass
    [HttpPut("{id:long}/reset-pass")]
    [Authorize("app_users.reset_pass")]
    public async Task<ActionResult> ResetPassword(
        [FromRoute]long id,
        [FromBody]ResetPasswordModel model,
        CancellationToken token = default
    ) {
        try {
            model.Password = SafeUrlEncoder.Decode(model.Password);
            model.ConfirmPassword = SafeUrlEncoder.Decode(model.ConfirmPassword);
            var user = await userMgr.FindByIdAsync(id.ToString());
            if (user == null) {
                return NotFound();
            }
            var resetToken = await userMgr.GeneratePasswordResetTokenAsync(user);
            var result = await userMgr.ResetPasswordAsync(
                user,
                resetToken,
                model.Password
            );
            if (result.Succeeded) {
                return Ok();
            }
            return BadRequest(result.GetErrorsString());
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not reset password for user {id} with {model.ToJson()}");
            return this.InternalServerError(ex);
        }
    }

    /// <summary>
    /// 锁定用户
    /// </summary>
    /// <param name="id">用户id</param>
    /// <param name="lockEndTime">锁定期限</param>
    /// <param name="token">取消标记</param>
    /// <response code="200">锁定用户成功。</response>
    /// <response code="404">用户不存在。</response>
    /// <response code="400">时间小于当前时间出错并返回信息。</response>
    /// <response code="500">服务器内部错误。</response>
    [HttpPut, Route("{id:long}/lock/{lockEndTime:datetime}")]
    [Authorize("app_users.lock")]
    public async Task<ActionResult> LockUser(
        long id,
        DateTime lockEndTime,
        CancellationToken token = default
    ) {
        try {
            var user = await userMgr.FindByIdAsync(id.ToString());
            if (user == null) {
                return NotFound();
            }
            if (lockEndTime < DateTime.Now) {
                return BadRequest($"Cannot be less than the current time");
            }
            var offset = new DateTimeOffset(
                lockEndTime,
                TimeZoneInfo.Local.GetUtcOffset(lockEndTime)
            );
            await userMgr.SetLockoutEndDateAsync(user, offset);
            return Ok();
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not Lock user by id {id} to {lockEndTime}");
            return this.InternalServerError(ex);
        }
    }

    /// <summary>
    /// 解锁用户
    /// </summary>
    /// <param name="id">用户id</param>
    /// <param name="token">取消标记</param>
    /// <response code="200">解锁用户成功。</response>
    /// <response code="404">用户不存在。</response>
    /// <response code="500">服务器内部错误。</response>
    [HttpPut("{id:long}/unlock")]
    [Authorize("app_users.unlock")]
    public async Task<ActionResult> Unlock(long id, CancellationToken token = default) {
        try {
            var user = await userMgr.FindByIdAsync(id.ToString());
            if (user == null) {
                return NotFound();
            }
            // await userMgr.SetLockoutEnabledAsync(user, false);
            await userMgr.SetLockoutEndDateAsync(
                user,
                null
            );
            await userMgr.ResetAccessFailedCountAsync(user);
            return Ok();
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not unlock user by id {id}");
            return this.InternalServerError(ex);
        }
    }

    /// <summary>
    /// 读取用户角色
    /// </summary>
    /// <param name="id">用户id</param>
    /// <param name="token">取消标记</param>
    /// <response code="200">读取用户角色成功。</response>
    /// <response code="404">用户不存在。</response>
    /// <response code="500">服务器内部错误。</response>
    [HttpGet("{id:long}/roles")]
    [Authorize("app_users.read_user_roles")]
    public async Task<ActionResult<ResponseModel<IList<AppRoleModel>>>> GetUserRoles(
        long id,
        CancellationToken token = default
    ) {
        try {
            var user = await userMgr.FindByIdAsync(id.ToString());
            if (user == null) {
                return NotFound();
            }
            var roleNames = await userMgr.GetRolesAsync(user);
            var roles = await roleMgr.Roles
                .Where(r => roleNames.Contains(r.Name!))
                .ToListAsync(token);
            var models = roles.Select(r => r.ToModel()).ToList();
            return new ResponseModel<IList<AppRoleModel>> { Data = models };
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not get roles for user {id} .");
            return this.InternalServerError(ex);
        }
    }

    /// <summary>
    /// 添加用户角色
    /// </summary>
    /// <param name="id">用户id</param>
    /// <param name="roleNames">角色名称列表，多个之间用`,`分割</param>
    /// <param name="token">取消标记</param>
    /// <response code="200">添加用户角色用户成功。</response>
    /// <response code="404">用户或角色不存在。</response>
    /// <response code="500">服务器内部错误。</response>
    [HttpPut("{id:long}/roles/{roleNames}")]
    [Authorize("app_users.add_role_to_user")]
    public async Task<ActionResult> AddUserToRole(
        [FromRoute]long id,
        [FromRoute]string roleNames,
        CancellationToken token = default
    ) {
        try {
            var user = await userMgr.FindByIdAsync(id.ToString());
            if (user == null) {
                return NotFound();
            }
            var arr = roleNames.Split(",", StringSplitOptions.RemoveEmptyEntries);
            foreach (var role in arr) {
                var exists = await roleMgr.RoleExistsAsync(role);
                if (exists) {
                    var isInRole = await userMgr.IsInRoleAsync(user, role);
                    if (!isInRole) {
                        await userMgr.AddToRoleAsync(user, role);
                    }
                }
            }
            return Ok();
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not add user {id} to role {roleNames}", ex);
            return this.InternalServerError(ex);
        }
    }

    /// <summary>
    /// 删除用户角色
    /// </summary>
    /// <param name="id">用户id</param>
    /// <param name="roleNames">角色名称，多个之间用`,`分割</param>
    /// <param name="token">取消标记</param>
    /// <response code="204">删除用户角色成功。</response>
    /// <response code="404">用户或角色不存在。</response>
    /// <response code="400">删除用户角色出错。</response>
    /// <response code="500">服务器内部错误。</response>
    [HttpDelete("{id:long}/roles/{roleNames}")]
    [ProducesResponseType(204)]
    [Authorize("app_users.remove_role_from_user")]
    public async Task<ActionResult> RemoveUserFromRole(
        long id,
        string roleNames,
        CancellationToken token = default
    ) {
        try {
            var user = await userMgr.FindByIdAsync(id.ToString());
            if (user == null) {
                return NotFound();
            }
            var arr = roleNames.Split(",", StringSplitOptions.RemoveEmptyEntries);
            foreach (var role in arr) {
                var isInRole = await userMgr.IsInRoleAsync(user, role);
                if (isInRole) {
                    await userMgr.RemoveFromRoleAsync(user, role);
                }
            }
            return NoContent();
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not remove user {id} from role {roleNames} .", ex);
            return this.InternalServerError(ex);
        }
    }

    private static bool TryParseOrganizeUnitIds(
        IList<StringIdNameEntity>? organizeUnits,
        out long[] ids
    ) {
        var result = new List<long>();
        if (organizeUnits != null) {
            foreach (var item in organizeUnits) {
                if (string.IsNullOrEmpty(item.Id) || !long.TryParse(item.Id, out var id)) {
                    ids = Array.Empty<long>();
                    return false;
                }
                result.Add(id);
            }
        }
        ids = result.Distinct().ToArray();
        return true;
    }

}
