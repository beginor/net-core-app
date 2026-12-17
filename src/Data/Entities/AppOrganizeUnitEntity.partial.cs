using Beginor.AppFx.Core;
using Beginor.NetCoreApp.Models;

#nullable disable

namespace Beginor.NetCoreApp.Data.Entities;

partial class AppOrganizeUnitEntity {

    public static AppOrganizeUnitModel ToModel(AppOrganizeUnitEntity entity) {
        return new AppOrganizeUnitModel {
            Id = entity.Id.ToString(),
            ParentId = entity.ParentId.ToString(),
            Name = entity.Name,
            Description = entity.Description,
            Sequence = entity.Sequence,
            Level = entity.Level,
            Expand = entity.Expand,
        };
    }

    public static void FromModel(AppOrganizeUnitEntity entity, AppOrganizeUnitModel model) {
        if (!string.IsNullOrEmpty(model.Id) && long.TryParse(model.Id, out var id)) {
            entity.Id = id;
        }
        if (string.IsNullOrEmpty(model.ParentId)) {
            entity.ParentId = 0;
        }
        else if (long.TryParse(model.ParentId, out var parentId)) {
            entity.ParentId = parentId;
        }
        entity.Name = model.Name;
        entity.Description = model.Description;
        entity.Sequence = model.Sequence;
        entity.Level = model.Level;
        entity.Expand = model.Expand;
    }

    public static StringIdNameEntity ToIdName(AppOrganizeUnitEntity entity) {
        return new StringIdNameEntity {
            Id = entity.Id.ToString(),
            Name = entity.Name,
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