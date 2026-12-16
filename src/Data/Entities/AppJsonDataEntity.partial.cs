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

    public virtual void FromModel(AppJsonDataModel model) {
        if (!string.IsNullOrEmpty(model.Id) && long.TryParse(model.Id, out var id)) {
            Id = id;
        }
        Value = model.Value;
        if (!string.IsNullOrEmpty(model.BusinessId) && long.TryParse(model.BusinessId, out var businessId)) {
            BusinessId = businessId;
        }
        Name = model.Name;
        UpdatedAt = model.UpdatedAt;
    }

}