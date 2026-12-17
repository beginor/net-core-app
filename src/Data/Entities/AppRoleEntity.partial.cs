using Beginor.AppFx.Core;
using Beginor.NetCoreApp.Models;

#nullable disable

namespace Beginor.NetCoreApp.Data.Entities;

partial class AppRoleEntity {

    public static AppRoleModel ToModel(AppRoleEntity entity) {
        return new AppRoleModel {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            IsAnonymous = entity.IsAnonymous,
            IsDefault = entity.IsDefault,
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

    public static StringIdNameEntity ToIdName(AppRoleEntity entity) {
        return new StringIdNameEntity {
            Id = entity.Id,
            Name = entity.Name,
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