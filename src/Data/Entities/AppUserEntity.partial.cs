using Beginor.AppFx.Core;
using Beginor.NetCoreApp.Models;

#nullable disable

namespace Beginor.NetCoreApp.Data.Entities;

partial class AppUserEntity {

    public static AppUserModel ToModel(AppUserEntity entity) {
        return new AppUserModel {
            Id = entity.Id,
            UserName = entity.UserName,
            Email = entity.Email,
            EmailConfirmed = entity.EmailConfirmed,
            PhoneNumber = entity.PhoneNumber,
            PhoneNumberConfirmed = entity.PhoneNumberConfirmed,
            LockoutEnabled = entity.LockoutEnabled,
            LockoutEnd = entity.LockoutEnd,
            AccessFailedCount = entity.AccessFailedCount,
            CreatedAt = entity.CreatedAt,
            LastLogin = entity.LastLogin,
            LoginCount = entity.LoginCount,
            Surname = entity.Surname,
            GivenName = entity.GivenName,
            DateOfBirth = entity.DateOfBirth,
            Gender = entity.Gender,
            StreetAddress = entity.StreetAddress,
            OrganizeUnit = entity.OrganizeUnit == null ? null : AppOrganizeUnitEntity.ToIdName(entity.OrganizeUnit),
        };
    }

    public static void FromModel(AppUserEntity entity, AppUserModel model) {
        if (!string.IsNullOrEmpty(model.Id)) {
            entity.Id = model.Id;
        }
        entity.UserName = model.UserName;
        entity.Email = model.Email;
        entity.EmailConfirmed = model.EmailConfirmed;
        entity.PhoneNumber = model.PhoneNumber;
        entity.PhoneNumberConfirmed = model.PhoneNumberConfirmed;
        entity.LockoutEnabled = model.LockoutEnabled;
        entity.LockoutEnd = model.LockoutEnd;
        entity.AccessFailedCount = model.AccessFailedCount;
        entity.CreatedAt = model.CreatedAt;
        entity.LastLogin = model.LastLogin;
        entity.LoginCount = model.LoginCount;
        entity.Surname = model.Surname;
        entity.GivenName = model.GivenName;
        entity.DateOfBirth = model.DateOfBirth;
        entity.Gender = model.Gender;
        entity.StreetAddress = model.StreetAddress;
        entity.DisplayName = model.Surname + model.GivenName;
        // Only replace OrganizeUnit when it actually changes, so a managed entity from the session is kept;
        if (model.OrganizeUnit != null && (entity.OrganizeUnit == null || entity.OrganizeUnit.Id.ToString() != model.OrganizeUnit.Id)) {
            entity.OrganizeUnit = AppOrganizeUnitEntity.FromIdName(model.OrganizeUnit);
        }
    }

    public static StringIdNameEntity ToIdName(AppUserEntity entity) {
        return new StringIdNameEntity {
            Id = entity.Id,
            Name = entity.DisplayName,
        };
    }

    public static AppUserEntity FromIdName(StringIdNameEntity model) {
        var entity = new AppUserEntity {
            Id = model.Id,
            // UserName is ignored on the way back;
            DisplayName = model.Name,
        };
        return entity;
    }

}