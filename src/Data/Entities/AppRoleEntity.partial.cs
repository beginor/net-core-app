using Beginor.AppFx.Core;
using Beginor.NetCoreApp.Models;

namespace Beginor.NetCoreApp.Data.Entities;

partial class AppRoleEntity {

    public virtual AppRoleModel ToModel() {
        return new AppRoleModel {
            Id = Id,
            Name = Name ?? string.Empty,
            Description = Description,
            IsAnonymous = IsAnonymous,
            IsDefault = IsDefault,
        };
    }

    public static AppRoleEntity FromModel(AppRoleModel source, AppRoleEntity? origin = null) {
        var entity = origin ?? new AppRoleEntity();
        if (origin == null && !string.IsNullOrEmpty(source.Id)) {
            entity.Id = source.Id;
        }
        entity.Name = source.Name;
        entity.Description = source.Description;
        entity.IsAnonymous = source.IsAnonymous;
        entity.IsDefault = source.IsDefault;
        return entity;
    }

    public virtual StringIdNameEntity ToIdName() {
        return new StringIdNameEntity {
            Id = Id,
            Name = Name,
        };
    }

    public static AppRoleEntity FromIdName(StringIdNameEntity model) {
        var entity = new AppRoleEntity {
            Id = model.Id ?? string.Empty,
            Name = model.Name,
        };
        return entity;
    }

}