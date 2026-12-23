using Beginor.AppFx.Core;
using Beginor.NetCoreApp.Models;

namespace Beginor.NetCoreApp.Data.Entities;

partial class AppOrganizeUnitEntity {

    public virtual AppOrganizeUnitModel ToModel() {
        return new AppOrganizeUnitModel {
            Id = Id.ToString(),
            ParentId = ParentId?.ToString(),
            Name = Name,
            Description = Description,
            Sequence = Sequence,
            Level = Level,
            Expand = Expand,
        };
    }

    public static AppOrganizeUnitEntity FromModel(AppOrganizeUnitModel source, AppOrganizeUnitEntity? origin = null) {
        var entity = origin ?? new AppOrganizeUnitEntity();
        if (origin == null && !string.IsNullOrEmpty(source.Id) && long.TryParse(source.Id, out var id)) {
            entity.Id = id;
        }
        if (string.IsNullOrEmpty(source.ParentId)) {
            entity.ParentId = null;
        }
        else if (long.TryParse(source.ParentId, out var parentId)) {
            entity.ParentId = parentId;
        }
        entity.Name = source.Name;
        entity.Description = source.Description;
        entity.Sequence = source.Sequence;
        entity.Level = source.Level;
        entity.Expand = source.Expand;
        return entity;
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
        entity.Name = model.Name ?? string.Empty;
        return entity;
    }

}