using Beginor.NetCoreApp.Models;

#nullable disable

namespace Beginor.NetCoreApp.Data.Entities;

partial class AppPrivilegeEntity {

    public virtual AppPrivilegeModel ToModel() {
        return new AppPrivilegeModel {
            Id = Id.ToString(),
            Module = Module,
            Name = Name,
            Description = Description,
            IsRequired = IsRequired,
        };
    }

    public static void FromModel(AppPrivilegeEntity entity, AppPrivilegeModel model) {
        if (!string.IsNullOrEmpty(model.Id) && long.TryParse(model.Id, out var id)) {
            entity.Id = id;
        }
        entity.Module = model.Module;
        entity.Name = model.Name;
        entity.Description = model.Description;
        entity.IsRequired = model.IsRequired;
    }

}