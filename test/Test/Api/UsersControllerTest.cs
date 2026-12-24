using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NUnit.Framework;
using Beginor.AppFx.Core;
using Beginor.NetCoreApp.Api.Controllers;
using Beginor.NetCoreApp.Common;
using Beginor.NetCoreApp.Models;

namespace Beginor.NetCoreApp.Test.Api;

[TestFixture]
public class UsersControllerTest : BaseTest<UsersController> {

    [Test]
    public void _01_CanResolveTarget() {
        Assert.That(Target, Is.Not.Null);
    }

    [Test]
    public async Task _02_CanAssignMultipleOrganizeUnits() {
        var userName = "m2m_test_" + Guid.NewGuid().ToString("N")[..8];
        var unitIds = new[] { "1", "1701657110807020486" };
        var model = new AppUserModel {
            UserName = userName,
            Email = userName + "@local.com",
            PhoneNumber = "02088888888",
            Surname = "测试",
            GivenName = "用户",
            OrganizeUnits = unitIds.Select(id => new StringIdNameEntity { Id = id }).ToList(),
        };
        var created = await Target.Create(model);
        Assert.That(created.Value?.Data, Is.Not.Null);
        var createdModel = created.Value!.Data!;
        var userId = createdModel.Id;
        try {
            var fetched = await Target.GetById(long.Parse(userId));
            var fetchedModel = fetched.Value?.Data;
            Assert.That(fetchedModel?.OrganizeUnits, Has.Count.EqualTo(2));
            Assert.That(
                fetchedModel!.OrganizeUnits!.Select(x => x.Id).OrderBy(x => x),
                Is.EqualTo(unitIds.OrderBy(x => x))
            );

            // replace with a single organize unit;
            createdModel.OrganizeUnits = new List<StringIdNameEntity> {
                new StringIdNameEntity { Id = unitIds[0] }
            };
            var principal = CreateTestPrincipal();
            principal.AddIdentity(new ClaimsIdentity(new[] {
                new Claim(AppClaimTypes.Privilege, "app_users.update")
            }));
            var controller = Target;
            controller.ControllerContext = new ControllerContext {
                HttpContext = new DefaultHttpContext { User = principal }
            };
            var updated = await controller.Update(long.Parse(userId), createdModel);
            var updatedModel = updated.Value?.Data;
            Assert.That(updatedModel?.OrganizeUnits, Has.Count.EqualTo(1));
            Assert.That(updatedModel!.OrganizeUnits![0].Id, Is.EqualTo(unitIds[0]));
        }
        finally {
            await Target.Delete(long.Parse(userId));
        }
    }

    [Test]
    public async Task _03_CanSearchUsersByOrganizeUnit() {
        var principal = CreateTestPrincipal();
        var controller = Target;
        controller.ControllerContext = new ControllerContext {
            HttpContext = new DefaultHttpContext { User = principal }
        };
        var result = await controller.GetAll(new UserSearchRequestModel {
            Skip = 0,
            Take = 10,
            OrganizeUnitId = 1701657110807020486L,
            SortBy = "CreatedAt:DESC",
        });
        Assert.That(result.Value, Is.Not.Null);
        Assert.That(result.Value!.Total, Is.GreaterThan(0));
        Assert.That(
            result.Value.Data.All(u => u.OrganizeUnits!.Any(x => x.Id == "1701657110807020486")),
            Is.True
        );
    }

}
