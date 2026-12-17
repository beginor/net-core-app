using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Beginor.AppFx.Api;
using Beginor.AppFx.Core;
using Beginor.NetCoreApp.Common;
using Beginor.NetCoreApp.Models;

namespace Beginor.NetCoreApp.Api.Controllers;

partial class AccountController {

    /// <summary>获取当前用户信息</summary>
    [HttpGet("user")] // GET /api/account/user
    [Authorize]
    public async Task<ActionResult<ResponseModel<AppUserModel>>> GetUser(CancellationToken token = default) {
        var userIdStr = User.GetUserId();
        if (userIdStr.IsNullOrEmpty()) {
            return Forbid();
        }
        if (!long.TryParse(userIdStr, out var userId)) {
            return Forbid();
        }
        return await usersCtrl.GetById(userId, token);
    }

    /// <summary>更新当前用户信息</summary>
    [HttpPut("user")] // PUT /api/account/user;
    [Authorize]
    public async Task<ActionResult<ResponseModel<AppUserModel>>> UpdateUser([FromBody]AppUserModel model, CancellationToken token = default) {
        var userIdStr = User.GetUserId();
        if (userIdStr.IsNullOrEmpty()) {
            return Forbid();
        }
        if (!long.TryParse(userIdStr, out var userId)) {
            return Forbid();
        }
        return await usersCtrl.Update(userId, model, token);
    }

    /// <summary>修改当前账户密码</summary>
    [HttpPut("password")] // PUT /api/account/password
    [Authorize]
    public async Task<ActionResult> ChangePassword([FromBody]ChangePasswordModel model, CancellationToken token = default) {
        var userId = User.GetUserId();
        var user = await userMgr.FindByIdAsync(userId!);
        if (user == null) {
            return Forbid();
        }
        try {
            model.CurrentPassword = SafeUrlEncoder.Decode(model.CurrentPassword);
            model.NewPassword = SafeUrlEncoder.Decode(model.NewPassword);
            model.ConfirmPassword = SafeUrlEncoder.Decode(model.ConfirmPassword);
            var isValid = await userMgr.CheckPasswordAsync(user, model.CurrentPassword);
            if (!isValid) {
                return BadRequest("Invalid current password!");
            }
            var result = await userMgr.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (result.Succeeded) {
                return Ok();
            }
            return BadRequest(result.Errors);
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not change password for user {user.UserName} with {model.ToJson()} .");
            return this.InternalServerError(ex);
        }
    }
}
