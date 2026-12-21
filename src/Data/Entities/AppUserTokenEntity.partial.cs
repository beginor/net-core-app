using Beginor.NetCoreApp.Models;

#nullable disable

namespace Beginor.NetCoreApp.Data.Entities;

partial class AppUserTokenEntity {

    public virtual AppUserTokenModel ToModel() {
        return new AppUserTokenModel {
            Id = Id.ToString(),
            Name = Name,
            Value = Value,
            Roles = Roles,
            Privileges = Privileges,
            Urls = Urls,
            ExpiresAt = ExpiresAt,
            UpdatedAt = UpdatedAt,
        };
    }

    public static AppUserTokenEntity FromModel(AppUserTokenModel source, AppUserTokenEntity origin = null) {
        var entity = origin ?? new AppUserTokenEntity();
        if (origin == null && !string.IsNullOrEmpty(source.Id) && long.TryParse(source.Id, out var id)) {
            entity.Id = id;
        }
        entity.Name = source.Name;
        entity.Value = source.Value;
        entity.Roles = source.Roles;
        entity.Privileges = source.Privileges;
        entity.Urls = source.Urls;
        entity.ExpiresAt = source.ExpiresAt;
        // User and UpdatedAt are assigned by the repository;
        return entity;
    }

}
