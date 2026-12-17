using Beginor.NetCoreApp.Models;

#nullable disable

namespace Beginor.NetCoreApp.Data.Entities;

partial class AppUserTokenEntity {

    public static AppUserTokenModel ToModel(AppUserTokenEntity entity) {
        return new AppUserTokenModel {
            Id = entity.Id.ToString(),
            Name = entity.Name,
            Value = entity.Value,
            Roles = entity.Roles,
            Privileges = entity.Privileges,
            Urls = entity.Urls,
            ExpiresAt = entity.ExpiresAt,
            UpdatedAt = entity.UpdatedAt,
        };
    }

    public static void FromModel(AppUserTokenEntity entity, AppUserTokenModel model) {
        if (!string.IsNullOrEmpty(model.Id) && long.TryParse(model.Id, out var id)) {
            entity.Id = id;
        }
        entity.Name = model.Name;
        entity.Value = model.Value;
        entity.Roles = model.Roles;
        entity.Privileges = model.Privileges;
        entity.Urls = model.Urls;
        entity.ExpiresAt = model.ExpiresAt;
        entity.UpdatedAt = model.UpdatedAt;
        // User is assigned by the repository;
    }

}