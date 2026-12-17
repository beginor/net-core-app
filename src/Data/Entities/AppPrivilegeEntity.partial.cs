using Beginor.NetCoreApp.Models;

#nullable disable

namespace Beginor.NetCoreApp.Data.Entities;

partial class AppPrivilegeEntity {

    public static AppPrivilegeModel ToModel(AppPrivilegeEntity entity) {
        return new AppPrivilegeModel {
            Id = entity.Id.ToString(),
            Module = entity.Module,
            Name = entity.Name,
            Description = entity.Description,
            IsRequired = entity.IsRequired,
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