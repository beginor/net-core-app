using Beginor.AppFx.Core;
using Beginor.NetCoreApp.Models;

#nullable disable

namespace Beginor.NetCoreApp.Data.Entities;

partial class AppRoleEntity {

    public virtual AppRoleModel ToModel() {
        return new AppRoleModel {
            Id = Id,
            Name = Name,
            Description = Description,
            IsAnonymous = IsAnonymous,
            IsDefault = IsDefault,
        };
    }

    public static void FromModel(AppRoleEntity entity, AppRoleModel model) {
        if (!string.IsNullOrEmpty(model.Id)) {
            entity.Id = model.Id;
        }
        entity.Name = model.Name;
        entity.Description = model.Description;
        entity.IsAnonymous = model.IsAnonymous;
        entity.IsDefault = model.IsDefault;
    }

    public virtual StringIdNameEntity ToIdName() {
        return new StringIdNameEntity {
            Id = Id,
            Name = Name,
        };
    }

    public static AppRoleEntity FromIdName(StringIdNameEntity model) {
        var entity = new AppRoleEntity {
            Id = model.Id,
            Name = model.Name,
        };
        return entity;
    }

}