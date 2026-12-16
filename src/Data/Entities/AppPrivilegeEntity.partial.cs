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

    public virtual void FromModel(AppPrivilegeModel model) {
        if (!string.IsNullOrEmpty(model.Id) && long.TryParse(model.Id, out var id)) {
            Id = id;
        }
        Module = model.Module;
        Name = model.Name;
        Description = model.Description;
        IsRequired = model.IsRequired;
    }

}