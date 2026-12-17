using Beginor.NetCoreApp.Models;

#nullable disable

namespace Beginor.NetCoreApp.Data.Entities;

partial class AppStorageEntity {

    public virtual AppStorageModel ToModel() {
        return new AppStorageModel {
            Id = Id.ToString(),
            AliasName = AliasName,
            RootFolder = RootFolder,
            Readonly = Readonly,
            Roles = Roles,
        };
    }

    public static void FromModel(AppStorageEntity entity, AppStorageModel model) {
        if (!string.IsNullOrEmpty(model.Id) && long.TryParse(model.Id, out var id)) {
            entity.Id = id;
        }
        entity.AliasName = model.AliasName;
        entity.RootFolder = model.RootFolder;
        entity.Readonly = model.Readonly;
        entity.Roles = model.Roles;
    }

}