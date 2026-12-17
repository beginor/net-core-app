using Beginor.AppFx.Core;
using Beginor.NetCoreApp.Models;

#nullable disable

namespace Beginor.NetCoreApp.Data.Entities;

partial class AppOrganizeUnitEntity {

    public virtual AppOrganizeUnitModel ToModel() {
        return new AppOrganizeUnitModel {
            Id = Id.ToString(),
            ParentId = ParentId.ToString(),
            Name = Name,
            Description = Description,
            Sequence = Sequence,
            Level = Level,
            Expand = Expand,
        };
    }

    public virtual void FromModel(AppOrganizeUnitModel model) {
        if (!string.IsNullOrEmpty(model.Id) && long.TryParse(model.Id, out var id)) {
            Id = id;
        }
        if (string.IsNullOrEmpty(model.ParentId)) {
            ParentId = 0;
        }
        else if (long.TryParse(model.ParentId, out var parentId)) {
            ParentId = parentId;
        }
        Name = model.Name;
        Description = model.Description;
        Sequence = model.Sequence;
        Level = model.Level;
        Expand = model.Expand;
    }

    public virtual StringIdNameEntity ToIdName() {
        return new StringIdNameEntity {
            Id = Id.ToString(),
            Name = Name,
        };
    }

    public static AppOrganizeUnitEntity FromIdName(StringIdNameEntity model) {
        var entity = new AppOrganizeUnitEntity();
        if (!string.IsNullOrEmpty(model.Id) && long.TryParse(model.Id, out var id)) {
            entity.Id = id;
        }
        entity.Name = model.Name;
        return entity;
    }

}