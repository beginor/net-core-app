using Beginor.AppFx.Core;
using Beginor.NetCoreApp.Models;

#nullable disable

namespace Beginor.NetCoreApp.Data.Entities;

partial class AppRoleEntity {

    public virtual AppRoleModel ToModel() {
        return new AppRoleModel {
            Id = Id.ToString(),
            Name = Name,
            Description = Description,
            IsAnonymous = IsAnonymous,
            IsDefault = IsDefault,
        };
    }

    public virtual void FromModel(AppRoleModel model) {
        if (!string.IsNullOrEmpty(model.Id)) {
            Id = model.Id;
        }
        Name = model.Name;
        Description = model.Description;
        IsAnonymous = model.IsAnonymous;
        IsDefault = model.IsDefault;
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
