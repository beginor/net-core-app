using Beginor.NetCoreApp.Models;

#nullable disable

namespace Beginor.NetCoreApp.Data.Entities;

partial class AppNavItemEntity {

    public static AppNavItemModel ToModel(AppNavItemEntity entity) {
        return new AppNavItemModel {
            Id = entity.Id.ToString(),
            ParentId = entity.ParentId?.ToString(),
            Title = entity.Title,
            Tooltip = entity.Tooltip,
            Icon = entity.Icon,
            Url = entity.Url,
            Sequence = entity.Sequence,
            Roles = entity.Roles,
            Target = entity.Target,
            FrameUrl = entity.FrameUrl,
            IsHidden = entity.IsHidden,
        };
    }

    public static void FromModel(AppNavItemEntity entity, AppNavItemModel model) {
        if (!string.IsNullOrEmpty(model.Id) && long.TryParse(model.Id, out var id)) {
            entity.Id = id;
        }
        entity.ParentId = long.TryParse(model.ParentId, out var parentId) ? parentId : null;
        entity.Title = model.Title;
        entity.Tooltip = model.Tooltip;
        entity.Icon = model.Icon;
        entity.Url = model.Url;
        entity.Sequence = model.Sequence;
        entity.Roles = model.Roles;
        entity.Target = model.Target;
        entity.FrameUrl = model.FrameUrl;
        entity.IsHidden = model.IsHidden;
        // Creator, CreatedAt, Updater, UpdatedAt, IsDeleted are assigned by the repository;
    }

}