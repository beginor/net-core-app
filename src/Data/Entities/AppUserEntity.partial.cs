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

    public virtual void FromModel(AppUserModel model) {
        if (!string.IsNullOrEmpty(model.Id)) {
            Id = model.Id;
        }
        UserName = model.UserName;
        Email = model.Email;
        EmailConfirmed = model.EmailConfirmed;
        PhoneNumber = model.PhoneNumber;
        PhoneNumberConfirmed = model.PhoneNumberConfirmed;
        LockoutEnabled = model.LockoutEnabled;
        LockoutEnd = model.LockoutEnd;
        AccessFailedCount = model.AccessFailedCount;
        CreatedAt = model.CreatedAt;
        LastLogin = model.LastLogin;
        LoginCount = model.LoginCount;
        Surname = model.Surname;
        GivenName = model.GivenName;
        DateOfBirth = model.DateOfBirth;
        Gender = model.Gender;
        StreetAddress = model.StreetAddress;
        DisplayName = model.Surname + model.GivenName;
        // Only replace OrganizeUnit when it actually changes, so a managed entity from the session is kept;
        if (model.OrganizeUnit != null && (OrganizeUnit == null || OrganizeUnit.Id.ToString() != model.OrganizeUnit.Id)) {
            OrganizeUnit = AppOrganizeUnitEntity.FromIdName(model.OrganizeUnit);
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