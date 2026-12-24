using System;
using System.Collections.Generic;
using System.Text.Json;
using NUnit.Framework;
using Beginor.AppFx.Core;
using Beginor.NetCoreApp.Data.Entities;
using Beginor.NetCoreApp.Models;

namespace Beginor.NetCoreApp.Test.Data;

[TestFixture]
public class ModelMappingTest {

    [Test]
    public void _01_CanMapAppUser() {
        var user = new AppUserEntity {
            Id = "000000001",
            UserName = "TestUser",
            Email = "test@example.com",
            DisplayName = "测试用户",
            Surname = "张",
            GivenName = "三",
            OrganizeUnits = new List<AppOrganizeUnitEntity> {
                new AppOrganizeUnitEntity { Id = 5, Name = "研发部" },
                new AppOrganizeUnitEntity { Id = 6, Name = "测试部" },
            },
        };
        var model = user.ToModel();
        Assert.That(model.Id, Is.EqualTo(user.Id));
        Assert.That(model.UserName, Is.EqualTo(user.UserName));
        Assert.That(model.Email, Is.EqualTo(user.Email));
        Assert.That(model.OrganizeUnits, Has.Count.EqualTo(2));
        Assert.That(model.OrganizeUnits![0].Id, Is.EqualTo("5"));
        Assert.That(model.OrganizeUnits[0].Name, Is.EqualTo("研发部"));
        Assert.That(model.OrganizeUnits[1].Id, Is.EqualTo("6"));
        // DisplayName on the entity is rebuilt from Surname + GivenName on the way back;
        var entity = AppUserEntity.FromModel(model);
        Assert.That(entity.Id, Is.EqualTo(user.Id));
        Assert.That(entity.UserName, Is.EqualTo(user.UserName));
        Assert.That(entity.DisplayName, Is.EqualTo("张三"));
        // OrganizeUnits is managed by the caller, so it is not mapped back;
        Assert.That(entity.OrganizeUnits, Is.Empty);
    }

    [Test]
    public void _02_CanMapAppUserToIdName() {
        var user = new AppUserEntity {
            Id = "000000001",
            UserName = "TestUser",
            DisplayName = "测试用户",
        };
        var idName = user.ToIdName();
        Assert.That(user.Id, Is.EqualTo(idName.Id));
        // StringIdNameEntity.Name comes from DisplayName, not UserName;
        Assert.That(user.DisplayName, Is.EqualTo(idName.Name));
        user = AppUserEntity.FromIdName(idName);
        Assert.That(user.Id, Is.EqualTo(idName.Id));
        Assert.That(user.DisplayName, Is.EqualTo(idName.Name));
        // UserName is ignored on the way back;
        Assert.That(user.UserName, Is.Null.Or.Empty);
    }

    [Test]
    public void _03_CanMapAppRole() {
        var role = new AppRoleEntity {
            Id = "000001",
            Name = "TestRole",
            Description = "测试角色",
            IsDefault = true,
        };
        var model = role.ToModel();
        Assert.That(model.Id, Is.EqualTo(role.Id));
        Assert.That(model.Name, Is.EqualTo(role.Name));
        Assert.That(model.Description, Is.EqualTo(role.Description));
        Assert.That(model.IsDefault, Is.EqualTo(role.IsDefault));
        Assert.That(model.IsAnonymous, Is.EqualTo(role.IsAnonymous));
        var entity = AppRoleEntity.FromModel(model);
        Assert.That(entity.Id, Is.EqualTo(role.Id));
        Assert.That(entity.Name, Is.EqualTo(role.Name));
    }

    [Test]
    public void _04_CanMapAppRoleToIdName() {
        var role = new AppRoleEntity {
            Id = "000001",
            Name = "TestRole",
        };
        var idName = role.ToIdName();
        Assert.That(role.Id, Is.EqualTo(idName.Id));
        Assert.That(role.Name, Is.EqualTo(idName.Name));
        role = AppRoleEntity.FromIdName(idName);
        Assert.That(role.Id, Is.EqualTo(idName.Id));
        Assert.That(role.Name, Is.EqualTo(idName.Name));
    }

    [Test]
    public void _05_CanMapAppOrganizeUnit() {
        var entity = new AppOrganizeUnitEntity {
            Id = 10,
            ParentId = 1,
            Code = "1/10",
            Name = "测试部门",
            Description = "说明",
            Sequence = 2.5f,
        };
        var model = entity.ToModel();
        Assert.That(model.Id, Is.EqualTo("10"));
        Assert.That(model.ParentId, Is.EqualTo("1"));
        Assert.That(model.Name, Is.EqualTo(entity.Name));
        Assert.That(model.Sequence, Is.EqualTo(entity.Sequence));
        var back = AppOrganizeUnitEntity.FromModel(model);
        Assert.That(back.Id, Is.EqualTo(entity.Id));
        Assert.That(back.ParentId, Is.EqualTo(entity.ParentId));
        Assert.That(back.Name, Is.EqualTo(entity.Name));
        // IdName mapping;
        var idName = entity.ToIdName();
        Assert.That(idName.Id, Is.EqualTo("10"));
        Assert.That(idName.Name, Is.EqualTo(entity.Name));
        back = AppOrganizeUnitEntity.FromIdName(idName);
        Assert.That(back.Id, Is.EqualTo(entity.Id));
        Assert.That(back.Name, Is.EqualTo(entity.Name));
    }

    [Test]
    public void _06_CanMapAppJsonData() {
        var entity = new AppJsonDataEntity {
            Id = 7,
            BusinessId = 42,
            Name = "测试数据",
            UpdatedAt = new DateTime(2024, 1, 2, 3, 4, 5),
        };
        var model = entity.ToModel();
        Assert.That(model.Id, Is.EqualTo("7"));
        Assert.That(model.BusinessId, Is.EqualTo("42"));
        Assert.That(model.Name, Is.EqualTo(entity.Name));
        Assert.That(model.UpdatedAt, Is.EqualTo(entity.UpdatedAt));
        var back = AppJsonDataEntity.FromModel(model);
        Assert.That(back.Id, Is.EqualTo(entity.Id));
        Assert.That(back.BusinessId, Is.EqualTo(entity.BusinessId));
        Assert.That(back.Name, Is.EqualTo(entity.Name));
    }

    [Test]
    public void _07_CanMapAppAttachment() {
        var entity = new AppAttachmentEntity {
            Id = 3,
            ContentType = "image/png",
            FileName = "test.png",
            Length = 1024,
            BusinessId = 88,
            FilePath = "2024/01/02/3.png",
            CreatedAt = new DateTime(2024, 1, 2),
            Creator = new AppUserEntity { Id = "u1", DisplayName = "管理员" },
        };
        var model = entity.ToModel();
        Assert.That(model.Id, Is.EqualTo("3"));
        Assert.That(model.CreatorId, Is.EqualTo("u1"));
        Assert.That(model.CreatorName, Is.EqualTo("管理员"));
        Assert.That(model.BusinessId, Is.EqualTo("88"));
        // Creator and CreatedAt are ignored on the way back;
        var back = AppAttachmentEntity.FromModel(model);
        Assert.That(back.Id, Is.EqualTo(entity.Id));
        Assert.That(back.ContentType, Is.EqualTo(entity.ContentType));
        Assert.That(back.FileName, Is.EqualTo(entity.FileName));
        Assert.That(back.BusinessId, Is.EqualTo(entity.BusinessId));
        Assert.That(back.Creator, Is.Null);
        Assert.That(back.CreatedAt, Is.EqualTo(default(DateTime)));
    }

    [Test]
    public void _08_CanMapAppNavItem() {
        var entity = new AppNavItemEntity {
            Id = 11,
            ParentId = null,
            Title = "首页",
            Url = "/home",
            Sequence = 1.5f,
            Roles = new[] { "admin" },
            IsHidden = false,
        };
        var model = entity.ToModel();
        Assert.That(model.Id, Is.EqualTo("11"));
        Assert.That(model.ParentId, Is.Null);
        Assert.That(model.Title, Is.EqualTo(entity.Title));
        var back = AppNavItemEntity.FromModel(model);
        Assert.That(back.Id, Is.EqualTo(entity.Id));
        Assert.That(back.ParentId, Is.Null);
        Assert.That(back.Title, Is.EqualTo(entity.Title));
        Assert.That(back.Roles, Is.EqualTo(entity.Roles));
    }

    [Test]
    public void _09_CanMapAppPrivilege() {
        var entity = new AppPrivilegeEntity {
            Id = 13,
            Module = "app_users",
            Name = "app_users.read",
            Description = "读取用户",
            IsRequired = true,
        };
        var model = entity.ToModel();
        Assert.That(model.Id, Is.EqualTo("13"));
        Assert.That(model.Module, Is.EqualTo(entity.Module));
        Assert.That(model.Name, Is.EqualTo(entity.Name));
        Assert.That(model.IsRequired, Is.EqualTo(entity.IsRequired));
        var back = AppPrivilegeEntity.FromModel(model);
        Assert.That(back.Id, Is.EqualTo(entity.Id));
        Assert.That(back.Module, Is.EqualTo(entity.Module));
        Assert.That(back.Name, Is.EqualTo(entity.Name));
    }

    [Test]
    public void _10_CanMapAppAuditLog() {
        var entity = new AppAuditLogEntity {
            Id = 17,
            Ip = "127.0.0.1",
            RequestPath = "/api/users",
            RequestMethod = "GET",
            UserName = "admin",
            StartAt = new DateTime(2024, 1, 2, 3, 4, 5),
            Duration = 12,
            ResponseCode = 200,
        };
        var model = entity.ToModel();
        Assert.That(model.Id, Is.EqualTo("17"));
        Assert.That(model.Ip, Is.EqualTo(entity.Ip));
        Assert.That(model.ResponseCode, Is.EqualTo(entity.ResponseCode));
        // Id is ignored on the way back;
        var back = AppAuditLogEntity.FromModel(model);
        Assert.That(back.Id, Is.EqualTo(default(long)));
        Assert.That(back.Ip, Is.EqualTo(entity.Ip));
        Assert.That(back.RequestPath, Is.EqualTo(entity.RequestPath));
    }

    [Test]
    public void _11_CanMapAppClientError() {
        var entity = new AppClientErrorEntity {
            Id = 19,
            UserName = "admin",
            OccuredAt = new DateTime(2024, 1, 2),
            UserAgent = "test-agent",
            Path = "/api/users",
            Message = "boom",
        };
        var model = entity.ToModel();
        Assert.That(model.Id, Is.EqualTo("19"));
        Assert.That(model.UserAgent, Is.EqualTo(entity.UserAgent));
        // Id is ignored on the way back;
        var back = AppClientErrorEntity.FromModel(model);
        Assert.That(back.Id, Is.EqualTo(default(long)));
        Assert.That(back.UserAgent, Is.EqualTo(entity.UserAgent));
        Assert.That(back.Message, Is.EqualTo(entity.Message));
    }

    [Test]
    public void _12_CanMapAppStorage() {
        var entity = new AppStorageEntity {
            Id = 21,
            AliasName = "docs",
            RootFolder = "/data/docs",
            Readonly = true,
            Roles = new[] { "admin" },
        };
        var model = entity.ToModel();
        Assert.That(model.Id, Is.EqualTo("21"));
        Assert.That(model.AliasName, Is.EqualTo(entity.AliasName));
        Assert.That(model.RootFolder, Is.EqualTo(entity.RootFolder));
        var back = AppStorageEntity.FromModel(model);
        Assert.That(back.Id, Is.EqualTo(entity.Id));
        Assert.That(back.AliasName, Is.EqualTo(entity.AliasName));
        Assert.That(back.Readonly, Is.EqualTo(entity.Readonly));
    }

    [Test]
    public void _13_CanMapAppUserToken() {
        var entity = new AppUserTokenEntity {
            Id = 23,
            Name = "api",
            Value = "token-value",
            Roles = new[] { "admin" },
            ExpiresAt = new DateTime(2025, 1, 2, 3, 4, 5),
            UpdatedAt = new DateTime(2024, 1, 2),
            User = new AppUserEntity { Id = "u1" },
        };
        var model = entity.ToModel();
        Assert.That(model.Id, Is.EqualTo("23"));
        Assert.That(model.Name, Is.EqualTo(entity.Name));
        Assert.That(model.Value, Is.EqualTo(entity.Value));
        // User is ignored on the way back;
        var back = AppUserTokenEntity.FromModel(model);
        Assert.That(back.Id, Is.EqualTo(entity.Id));
        Assert.That(back.Name, Is.EqualTo(entity.Name));
        Assert.That(back.User, Is.Null);
        // Id is kept from origin when updating;
        var origin = new AppUserTokenEntity { Id = 99 };
        var updated = AppUserTokenEntity.FromModel(model, origin);
        Assert.That(updated.Id, Is.EqualTo(99));
        Assert.That(updated.Name, Is.EqualTo(entity.Name));
    }

    [Test]
    public void _14_CanMapAppLog() {
        var entity = new AppLogEntity {
            Id = 25,
            CreatedAt = new DateTime(2024, 1, 2),
            Thread = "1",
            Level = "INFO",
            Logger = "Test",
            Message = "hello",
            Exception = string.Empty,
        };
        var model = entity.ToModel();
        Assert.That(model.Id, Is.EqualTo("25"));
        Assert.That(model.Level, Is.EqualTo(entity.Level));
        Assert.That(model.Message, Is.EqualTo(entity.Message));
    }

}