using System.Linq;
using Beginor.AppFx.Core;
using Beginor.NetCoreApp.Models;

namespace Beginor.NetCoreApp.Data.Entities;

partial class AppUserEntity {

    public virtual AppUserModel ToModel() {
        return new AppUserModel {
            Id = Id,
            UserName = UserName ?? string.Empty,
            Email = Email ?? string.Empty,
            EmailConfirmed = EmailConfirmed,
            PhoneNumber = PhoneNumber ?? string.Empty,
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
            OrganizeUnits = OrganizeUnits.Select(x => x.ToIdName()).ToList(),
        };
    }

    public static AppUserEntity FromModel(AppUserModel source, AppUserEntity? origin = null) {
        var entity = origin ?? new AppUserEntity();
        if (origin == null && !string.IsNullOrEmpty(source.Id)) {
            entity.Id = source.Id;
        }
        entity.UserName = source.UserName;
        entity.Email = source.Email;
        entity.EmailConfirmed = source.EmailConfirmed;
        entity.PhoneNumber = source.PhoneNumber;
        entity.PhoneNumberConfirmed = source.PhoneNumberConfirmed;
        entity.LockoutEnabled = source.LockoutEnabled;
        entity.LockoutEnd = source.LockoutEnd;
        // CreatedAt, LastLogin, LoginCount and AccessFailedCount are managed by the database or Identity;
        entity.Surname = source.Surname;
        entity.GivenName = source.GivenName;
        entity.DateOfBirth = source.DateOfBirth;
        entity.Gender = source.Gender;
        entity.StreetAddress = source.StreetAddress;
        entity.DisplayName = source.Surname + source.GivenName;
        // OrganizeUnits is managed by the caller, so it is not mapped here;
        return entity;
    }

    public virtual StringIdNameEntity ToIdName() {
        return new StringIdNameEntity {
            Id = Id,
            Name = DisplayName,
        };
    }

    public static AppUserEntity FromIdName(StringIdNameEntity model) {
        var entity = new AppUserEntity {
            Id = model.Id ?? string.Empty,
            // UserName is ignored on the way back;
            DisplayName = model.Name,
        };
        return entity;
    }

}