using Beginor.NetCoreApp.Models;

#nullable disable

namespace Beginor.NetCoreApp.Data.Entities;

partial class AppAttachmentEntity {

    public virtual AppAttachmentModel ToModel() {
        return new AppAttachmentModel {
            Id = Id.ToString(),
            ContentType = ContentType,
            CreatedAt = CreatedAt,
            CreatorId = Creator?.Id,
            CreatorName = Creator?.DisplayName,
            FileName = FileName,
            Length = Length,
            BusinessId = BusinessId.ToString(),
            FilePath = FilePath,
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