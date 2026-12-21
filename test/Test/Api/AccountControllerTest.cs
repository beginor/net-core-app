using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Beginor.NetCoreApp.Api.Controllers;
using Beginor.NetCoreApp.Common;
using Beginor.NetCoreApp.Data.Entities;
using Beginor.NetCoreApp.Data.Repositories;
using Beginor.NetCoreApp.Models;

namespace Beginor.NetCoreApp.Test.Api;

[TestFixture]
public class AccountControllerTest : BaseTest<AccountController> {

    // controllers are registered as transient, keep the resolved instance;
    private AccountController controller;
    private UserManager<AppUserEntity> userMgr;
    private RoleManager<AppRoleEntity> roleMgr;
    private IAppUserTokenRepository tokenRepo;
    private List<long> tokenIds;
    private string originalSurname;
    private string originalGivenName;

    [SetUp]
    public async Task SetUp() {
        userMgr = ServiceProvider.GetRequiredService<UserManager<AppUserEntity>>();
        roleMgr = ServiceProvider.GetRequiredService<RoleManager<AppRoleEntity>>();
        tokenRepo = ServiceProvider.GetRequiredService<IAppUserTokenRepository>();
        tokenIds = new List<long>();
        controller = Target;
        var httpContext = new DefaultHttpContext();
        // GetInfo reads Request.Query, a bare DefaultHttpContext has no request feature;
        httpContext.Features.Set<IHttpRequestFeature>(new HttpRequestFeature());
        httpContext.User = CreateTestPrincipal();
        controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
        var admin = await userMgr.FindByNameAsync("admin");
        originalSurname = admin?.Surname;
        originalGivenName = admin?.GivenName;
    }

    [TearDown]
    public async Task TearDown() {
        foreach (var id in tokenIds) {
            await tokenRepo.DeleteAsync(id);
        }
        tokenIds.Clear();
        // restore admin profile so the shared database stays unchanged;
        var admin = await userMgr.FindByNameAsync("admin");
        if (admin != null) {
            admin.Surname = originalSurname;
            admin.GivenName = originalGivenName;
            await userMgr.UpdateAsync(admin);
        }
    }

    [Test]
    public void _01_CanResolveTarget() {
        Assert.That(controller, Is.Not.Null);
    }

    [Test]
    public async Task _02_GetInfo_ShouldReturnProfileClaims() {
        var admin = await userMgr.FindByNameAsync("admin");
        Assert.That(admin, Is.Not.Null);
        admin.Surname = "测试";
        admin.GivenName = "管理员";
        Assert.That((await userMgr.UpdateAsync(admin)).Succeeded, Is.True);

        var info = (await controller.GetInfo()).Value?.Data;
        Assert.That(info, Is.Not.Null);
        Assert.That(info.UserName, Is.EqualTo("admin"));
        // profile claims are cached instead of written into the token,
        // account info must still carry them for the client;
        Assert.That(info.Surname, Is.EqualTo("测试"));
        Assert.That(info.GivenName, Is.EqualTo("管理员"));
    }

    [Test]
    public async Task _03_Save_ShouldRejectUnauthorizedAccess() {
        var invalidRole = await controller.Save(
            CreateTokenModel(new[] { "__invalid_role__" }, Array.Empty<string>())
        );
        Assert.That(invalidRole.Result, Is.InstanceOf<ForbidResult>());

        var invalidPrivilege = await controller.Save(
            CreateTokenModel(Array.Empty<string>(), new[] { "__invalid_privilege__" })
        );
        Assert.That(invalidPrivilege.Result, Is.InstanceOf<ForbidResult>());
    }

    [Test]
    public async Task _04_SaveAndUpdate_ShouldEnforceCurrentUserAccess() {
        var admin = await userMgr.FindByNameAsync("admin");
        Assert.That(admin, Is.Not.Null);
        var roles = await userMgr.GetRolesAsync(admin);
        Assert.That(roles, Is.Not.Empty);
        var role = await roleMgr.FindByNameAsync(roles.First());
        Assert.That(role, Is.Not.Null);
        var privileges = (await roleMgr.GetClaimsAsync(role))
            .Where(claim => claim.Type == AppClaimTypes.Privilege)
            .Select(claim => claim.Value)
            .Take(1)
            .ToArray();
        Assert.That(privileges, Is.Not.Empty);

        var model = CreateTokenModel(roles.Take(1).ToArray(), privileges);
        var saved = await controller.Save(model);
        Assert.That(saved.Value?.Data, Is.Not.Null);
        var id = long.Parse(saved.Value.Data.Id);
        tokenIds.Add(id);

        var update = CreateTokenModel(
            roles.Take(1).ToArray(),
            new[] { "__invalid_privilege__" }
        );
        var updated = await controller.Update(id, update);
        Assert.That(updated.Result, Is.InstanceOf<ForbidResult>());

        var current = await tokenRepo.GetTokenForUserAsync(id, controller.User);
        Assert.That(current, Is.Not.Null);
        Assert.That(current.Privileges, Is.EqualTo(privileges));
    }

    private static AppUserTokenModel CreateTokenModel(
        string[] roles,
        string[] privileges
    ) {
        var value = Guid.NewGuid().ToString("N");
        return new AppUserTokenModel {
            Name = $"t{value[..12]}",
            Value = value,
            Roles = roles,
            Privileges = privileges,
            UpdatedAt = DateTime.Now
        };
    }

}
