using System;
using System.Threading;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using NHibernate.Linq;
using Beginor.AppFx.Api;
using Beginor.AppFx.Core;
using Beginor.NetCoreApp.Api.Authorization;
using Beginor.NetCoreApp.Common;
using Beginor.NetCoreApp.Data.Entities;
using Beginor.NetCoreApp.Data.Repositories;
using Beginor.NetCoreApp.Models;

namespace Beginor.NetCoreApp.Api.Controllers;

/// <summary>账户 API</summary>
[Route("api/account")]
[ApiController]
public partial class AccountController(
    ILogger<AccountController> logger,
    UserManager<AppUserEntity> userMgr,
    RoleManager<AppRoleEntity> roleMgr,
    IOptionsSnapshot<JwtOption> jwt,
    IAppNavItemRepository navRepo,
    IDistributedCache cache,
    IUserTokenValidator userTokenValidator,
    IAppUserTokenRepository userTokenRepo,
    UsersController usersCtrl,
    IAppPrivilegeRepository privilegeRepo,
    ICaptchaGenerator captcha
) : Controller {

    protected override void Dispose(bool disposing) {
        if (disposing) {
            // dispose managed resource here
        }
        base.Dispose(disposing);
    }

    /// <summary>获取用户登录信息</summary>
    /// <response code="200">返回用户信息</response>
    /// <response code="403">用户未登录</response>
    /// <response code="404">用户不存在</response>
    /// <response code="500">服务器内部错误</response>
    [HttpGet("")]
    [ResponseCache(NoStore = true, Duration = 0)]
    public async Task<ActionResult<ResponseModel<AccountInfoModel>>> GetInfo(CancellationToken token = default) {
        try {
            var userId = string.Empty;
            if (Request.Query.TryGetValue(Consts.TmpToken, out var value)) {
                var tmpToken = value.ToString();
                if (tmpToken.IsNotNullOrEmpty()) {
                    var key = string.Format(CacheKeyFormat.TmpToken, tmpToken);
                    userId = await cache.GetStringAsync(key, token);
                    await cache.RemoveAsync(key, token);
                }
            }
            if (userId.IsNullOrEmpty()) {
                userId = this.GetUserId();
            }
            ClaimsIdentity? identity = null;
            if (userId.IsNotNullOrEmpty()) {
                var user = await userMgr.FindByIdAsync(userId!);
                if (user != null) {
                    identity = await CreateIdentityAsync(user, token);
                }
            }
            identity ??= await CreateAnonymousIdentity(token);
            var info = await CreateAccountInfoModel(identity, token);
            return new ResponseModel<AccountInfoModel> { Data = info };
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not get user account info.");
            return this.InternalServerError(ex);
        }
    }

    [HttpGet("token")]
    [Authorize("account.get_info_by_token")]
    [ResponseCache(NoStore = true, Duration = 0)]
    public async Task<ActionResult<ResponseModel<AccountInfoModel>>> GetInfoByToken(CancellationToken token = default) {
        var identity = User.Identity as ClaimsIdentity;
        if (identity == null) {
            var anonymousIdentity = await CreateAnonymousIdentity(token);
            var anonymousInfo = await CreateAccountInfoModel(anonymousIdentity, token);
            anonymousInfo.Token = CreateJwtToken(anonymousIdentity);
            return new ResponseModel<AccountInfoModel> { Data = anonymousInfo };
        }
        // the token identity carries the owner user name in ClaimTypes.Name;
        var userEntity = await userMgr.FindByNameAsync(identity.Name!);
        if (userEntity == null) {
            return NotFound();
        }
        var userIdentity = await CreateIdentityAsync(userEntity, token);
        var info = await CreateAccountInfoModel(userIdentity, token);
        info.Token = CreateJwtToken(userIdentity);
        return new ResponseModel<AccountInfoModel> { Data = info };
    }

    /// <summary>用户登录</summary>
    /// <response code="200">登录成功</response>
    /// <response code="400">登录失败，返回错误信息</response>
    /// <response code="500">服务器内部错误</response>
    [HttpPost("")]
    public async Task<ActionResult> SignIn(
        [FromBody]AccountLoginModel model,
        CancellationToken token = default
    ) {
        try {
            model.UserName = SafeUrlEncoder.Decode(model.UserName);
            model.Password = SafeUrlEncoder.Decode(model.Password);
            var validCaptcha = await captcha.ValidateCodeAsync(model.Captcha, token);
            if (!validCaptcha) {
                return BadRequest("验证码错误，请重试！");
            }
            var user = await userMgr.FindByNameAsync(model.UserName);
            if (user == null) {
                return BadRequest($"登录失败， 请重试!");
            }
            if (await userMgr.IsLockedOutAsync(user)) {
                return BadRequest($"用户 {model.UserName} 已经被锁定!");
            }
            var hasPassword = await userMgr.HasPasswordAsync(user);
            if (!hasPassword) {
                return BadRequest(
                    $"用户 {model.UserName} 没有设置密码， 无法使用密码登录!"
                );
            }
            var isValid = await userMgr.CheckPasswordAsync(
                user,
                model.Password
            );
            if (!isValid) {
                await userMgr.AccessFailedAsync(user);
                return BadRequest(
                    $"登录失败， 请重试！"
                );
            }
            // update user last login and login count;
            user.LastLogin = DateTime.Now;
            user.LoginCount += 1;
            user.AccessFailedCount = 0;
            await userMgr.UpdateAsync(user);
            var identity = await CreateIdentityAsync(user, token);
            // create a jwt token;
            var result = CreateJwtToken(identity);
            return Ok(result);
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not signin user {model.ToJson()}.");
            return this.InternalServerError(ex);
        }
    }

    private async Task<AccountInfoModel> CreateAccountInfoModel(
        ClaimsIdentity user,
        CancellationToken token = default
    ) {
        var info = new AccountInfoModel {
            Id = user.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value,
            UserName = user.Claims.First(c => c.Type == ClaimTypes.Name).Value,
        };
        var cachedClaims = await cache.GetUserClaimsAsync(info.Id, token);
        // profile claims are saved into cache, not into the token;
        var profileClaims = user.Claims.Concat(cachedClaims);
        info.Surname = profileClaims.FirstOrDefault(c => c.Type == ClaimTypes.Surname)?.Value;
        info.GivenName = profileClaims.FirstOrDefault(c => c.Type == ClaimTypes.GivenName)?.Value;
        info.Roles = cachedClaims
            .Where(c => c.Type == ClaimTypes.Role)
            .Select(c => c.Value)
            .Distinct()
            .ToDictionary(r => r, _ => true);
        info.Privileges = cachedClaims
            .Where(c => c.Type == AppClaimTypes.Privilege)
            .Select(c => c.Value)
            .Distinct()
            .ToDictionary(p => p, _ => true);
        info.Token = CreateJwtToken(user);
        return info;
    }

    private string CreateJwtToken(ClaimsIdentity identity) {
        var handler = new JwtSecurityTokenHandler();
        var descriptor = new SecurityTokenDescriptor {
            Subject = identity,
            Expires = DateTime.UtcNow.Add(jwt.Value.ExpireTimeSpan),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(jwt.Value.SecretKey),
                SecurityAlgorithms.HmacSha256Signature
            )
        };
        var securityToken = handler.CreateToken(descriptor);
        var jwtToken = handler.WriteToken(securityToken);
        return jwtToken;
    }

    private async Task<ClaimsIdentity> CreateIdentityAsync(
        AppUserEntity user,
        CancellationToken token = default
    ) {
        // create a identity;
        var identity = new ClaimsIdentity();
        identity.AddClaim(
            new Claim(ClaimTypes.NameIdentifier, user.Id)
        );
        identity.AddClaim(
            new Claim(ClaimTypes.Name, user.UserName!)
        );
        // save profile claims from user entity to cache;
        var claimsToCache = new List<Claim>();
        foreach (var unit in user.OrganizeUnits) {
            claimsToCache.Add(new Claim(AppClaimTypes.OrganizeUnitId, unit.Id.ToString()));
            claimsToCache.Add(new Claim(AppClaimTypes.OrganizeUnitCode, unit.Code ?? string.Empty));
        }
        claimsToCache.AddRange(new[] {
            new Claim(ClaimTypes.Surname, user.Surname ?? string.Empty),
            new (ClaimTypes.GivenName, user.GivenName ?? string.Empty),
            new (ClaimTypes.DateOfBirth, user.DateOfBirth ?? "1970-1-1"),
            new Claim(ClaimTypes.Gender, user.Gender ?? "保密"),
            new Claim(ClaimTypes.StreetAddress, user.StreetAddress ?? string.Empty)
        });
        // role as claim;
        var roles = await userMgr.GetRolesAsync(user);
        // add role and role claims;
        foreach (var roleName in roles) {
            claimsToCache.Add(new Claim(ClaimTypes.Role, roleName));
            var role = await roleMgr.FindByNameAsync(roleName);
            if (role == null) {
                continue;
            }
            // role claims is role's privileges
            var roleClaims = await roleMgr.GetClaimsAsync(role);
            foreach (var roleClaim in roleClaims) {
                if (!identity.Claims.Any(c => c.Type == roleClaim.Type && c.Value == roleClaim.Value)) {
                    claimsToCache.Add(roleClaim);
                }
            }
        }
        await cache.SetUserClaimsAsync(
            user.Id,
            claimsToCache.ToArray(),
            jwt.Value.ExpireTimeSpan,
            token
        );
        return identity;
    }

    private async Task<ClaimsIdentity> CreateAnonymousIdentity(
        CancellationToken token = default
    ) {
        var identity = new ClaimsIdentity();
        identity.AddClaim(
            new Claim(ClaimTypes.NameIdentifier, string.Empty)
        );
        identity.AddClaim(
            new Claim(ClaimTypes.Name, "anonymous")
        );
        identity.AddClaim(
            new Claim(ClaimTypes.Surname, "匿名")
        );
        identity.AddClaim(
            new Claim(ClaimTypes.GivenName, "用户")
        );
        // save role and role privileges to cache;
        var claimsToCache = new List<Claim>();
        // role as claim;
        var roles = await roleMgr.Roles
            .Where(r => r.IsAnonymous == true)
            .ToListAsync(token);
        // add role and role claims;
        if (roles != null) {
            foreach (var role in roles) {
                claimsToCache.Add(new Claim(ClaimTypes.Role, role.Name!));
                // var role = await roleMgr.FindByNameAsync(roleName);
                var roleClaims = await roleMgr.GetClaimsAsync(role);
                foreach (var roleClaim in roleClaims) {
                    if (!identity.Claims.Any(c => c.Type == roleClaim.Type && c.Value == roleClaim.Value)) {
                        claimsToCache.Add(roleClaim);
                    }
                }
            }
        }
        await cache.SetUserClaimsAsync(
            "anonymous",
            claimsToCache.ToArray(),
            jwt.Value.ExpireTimeSpan,
            token
        );
        return identity;
    }
}
