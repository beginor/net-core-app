using Beginor.NetCoreApp.Models;

#nullable disable

namespace Beginor.NetCoreApp.Data.Entities;

partial class AppNavItemEntity {

    public virtual AppNavItemModel ToModel() {
        return new AppNavItemModel {
            Id = Id.ToString(),
            ParentId = ParentId?.ToString(),
            Title = Title,
            Tooltip = Tooltip,
            Icon = Icon,
            Url = Url,
            Sequence = Sequence,
            Roles = Roles,
            Target = Target,
            FrameUrl = FrameUrl,
            IsHidden = IsHidden,
        };
    }

    public static AppNavItemEntity FromModel(AppNavItemModel source, AppNavItemEntity origin = null) {
        var entity = origin ?? new AppNavItemEntity();
        if (origin == null && !string.IsNullOrEmpty(source.Id) && long.TryParse(source.Id, out var id)) {
            entity.Id = id;
        }
        entity.ParentId = long.TryParse(source.ParentId, out var parentId) ? parentId : null;
        entity.Title = source.Title;
        entity.Tooltip = source.Tooltip;
        entity.Icon = source.Icon;
        entity.Url = source.Url;
        entity.Sequence = source.Sequence;
        entity.Roles = source.Roles;
        entity.Target = source.Target;
        entity.FrameUrl = source.FrameUrl;
        entity.IsHidden = source.IsHidden;
        // Creator, CreatedAt, Updater, UpdatedAt, IsDeleted are assigned by the repository;
        return entity;
    }

}