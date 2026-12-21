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

    public static AppAttachmentEntity FromModel(AppAttachmentModel source, AppAttachmentEntity origin = null) {
        var entity = origin ?? new AppAttachmentEntity();
        if (origin == null && !string.IsNullOrEmpty(source.Id) && long.TryParse(source.Id, out var id)) {
            entity.Id = id;
        }
        entity.ContentType = source.ContentType;
        entity.FileName = source.FileName;
        entity.Length = source.Length;
        if (!string.IsNullOrEmpty(source.BusinessId) && long.TryParse(source.BusinessId, out var businessId)) {
            entity.BusinessId = businessId;
        }
        entity.FilePath = source.FilePath;
        // Creator and CreatedAt are assigned by the repository;
        return entity;
    }

}