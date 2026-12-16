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

    public virtual void FromModel(AppNavItemModel model) {
        if (!string.IsNullOrEmpty(model.Id) && long.TryParse(model.Id, out var id)) {
            Id = id;
        }
        ParentId = long.TryParse(model.ParentId, out var parentId) ? parentId : null;
        Title = model.Title;
        Tooltip = model.Tooltip;
        Icon = model.Icon;
        Url = model.Url;
        Sequence = model.Sequence;
        Roles = model.Roles;
        Target = model.Target;
        FrameUrl = model.FrameUrl;
        IsHidden = model.IsHidden;
        // Creator, CreatedAt, Updater, UpdatedAt, IsDeleted are assigned by the repository;
    }

}