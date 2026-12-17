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