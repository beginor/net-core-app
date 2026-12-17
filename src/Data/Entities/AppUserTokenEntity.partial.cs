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