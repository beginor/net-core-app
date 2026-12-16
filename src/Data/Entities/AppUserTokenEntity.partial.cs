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

    public virtual void FromModel(AppUserTokenModel model) {
        if (!string.IsNullOrEmpty(model.Id) && long.TryParse(model.Id, out var id)) {
            Id = id;
        }
        Name = model.Name;
        Value = model.Value;
        Roles = model.Roles;
        Privileges = model.Privileges;
        Urls = model.Urls;
        ExpiresAt = model.ExpiresAt;
        UpdatedAt = model.UpdatedAt;
        // User is assigned by the repository;
    }

}