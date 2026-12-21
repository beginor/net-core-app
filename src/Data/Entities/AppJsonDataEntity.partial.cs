using Beginor.NetCoreApp.Models;

#nullable disable

namespace Beginor.NetCoreApp.Data.Entities;

partial class AppJsonDataEntity {

    public virtual AppJsonDataModel ToModel() {
        return new AppJsonDataModel {
            Id = Id.ToString(),
            Value = Value,
            BusinessId = BusinessId.ToString(),
            Name = Name,
            UpdatedAt = UpdatedAt,
        };
    }

    public static AppJsonDataEntity FromModel(AppJsonDataModel source, AppJsonDataEntity origin = null) {
        var entity = origin ?? new AppJsonDataEntity();
        if (origin == null && !string.IsNullOrEmpty(source.Id) && long.TryParse(source.Id, out var id)) {
            entity.Id = id;
        }
        entity.Value = source.Value;
        if (!string.IsNullOrEmpty(source.BusinessId) && long.TryParse(source.BusinessId, out var businessId)) {
            entity.BusinessId = businessId;
        }
        entity.Name = source.Name;
        // UpdatedAt is assigned by the caller;
        return entity;
    }

}