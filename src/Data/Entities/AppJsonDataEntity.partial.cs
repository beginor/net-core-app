using Beginor.NetCoreApp.Models;

#nullable disable

namespace Beginor.NetCoreApp.Data.Entities;

partial class AppJsonDataEntity {

    public static AppJsonDataModel ToModel(AppJsonDataEntity entity) {
        return new AppJsonDataModel {
            Id = entity.Id.ToString(),
            Value = entity.Value,
            BusinessId = entity.BusinessId.ToString(),
            Name = entity.Name,
            UpdatedAt = entity.UpdatedAt,
        };
    }

    public static void FromModel(AppJsonDataEntity entity, AppJsonDataModel model) {
        if (!string.IsNullOrEmpty(model.Id) && long.TryParse(model.Id, out var id)) {
            entity.Id = id;
        }
        entity.Value = model.Value;
        if (!string.IsNullOrEmpty(model.BusinessId) && long.TryParse(model.BusinessId, out var businessId)) {
            entity.BusinessId = businessId;
        }
        entity.Name = model.Name;
        entity.UpdatedAt = model.UpdatedAt;
    }

}