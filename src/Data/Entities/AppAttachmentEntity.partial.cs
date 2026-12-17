using Beginor.NetCoreApp.Models;

#nullable disable

namespace Beginor.NetCoreApp.Data.Entities;

partial class AppAttachmentEntity {

    public static AppAttachmentModel ToModel(AppAttachmentEntity entity) {
        return new AppAttachmentModel {
            Id = entity.Id.ToString(),
            ContentType = entity.ContentType,
            CreatedAt = entity.CreatedAt,
            CreatorId = entity.Creator?.Id,
            CreatorName = entity.Creator?.DisplayName,
            FileName = entity.FileName,
            Length = entity.Length,
            BusinessId = entity.BusinessId.ToString(),
            FilePath = entity.FilePath,
        };
    }

    public static void FromModel(AppAttachmentEntity entity, AppAttachmentModel model) {
        if (!string.IsNullOrEmpty(model.Id) && long.TryParse(model.Id, out var id)) {
            entity.Id = id;
        }
        entity.ContentType = model.ContentType;
        entity.FileName = model.FileName;
        entity.Length = model.Length;
        if (!string.IsNullOrEmpty(model.BusinessId) && long.TryParse(model.BusinessId, out var businessId)) {
            entity.BusinessId = businessId;
        }
        entity.FilePath = model.FilePath;
        // Creator and CreatedAt are assigned by the repository;
    }

}