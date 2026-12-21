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

    public static AppPrivilegeEntity FromModel(AppPrivilegeModel source, AppPrivilegeEntity origin = null) {
        var entity = origin ?? new AppPrivilegeEntity();
        if (origin == null && !string.IsNullOrEmpty(source.Id) && long.TryParse(source.Id, out var id)) {
            entity.Id = id;
        }
        entity.Module = source.Module;
        entity.Name = source.Name;
        entity.Description = source.Description;
        entity.IsRequired = source.IsRequired;
        return entity;
    }

}