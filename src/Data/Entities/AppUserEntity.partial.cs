using Beginor.AppFx.Core;
using Beginor.NetCoreApp.Models;

#nullable disable

namespace Beginor.NetCoreApp.Data.Entities;

partial class AppUserEntity {

    public virtual AppUserModel ToModel() {
        return new AppUserModel {
            Id = Id,
            UserName = UserName,
            Email = Email,
            EmailConfirmed = EmailConfirmed,
            PhoneNumber = PhoneNumber,
            PhoneNumberConfirmed = PhoneNumberConfirmed,
            LockoutEnabled = LockoutEnabled,
            LockoutEnd = LockoutEnd,
            AccessFailedCount = AccessFailedCount,
            CreatedAt = CreatedAt,
            LastLogin = LastLogin,
            LoginCount = LoginCount,
            Surname = Surname,
            GivenName = GivenName,
            DateOfBirth = DateOfBirth,
            Gender = Gender,
            StreetAddress = StreetAddress,
            OrganizeUnit = OrganizeUnit?.ToIdName(),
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

    public virtual StringIdNameEntity ToIdName() {
        return new StringIdNameEntity {
            Id = Id,
            Name = DisplayName,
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