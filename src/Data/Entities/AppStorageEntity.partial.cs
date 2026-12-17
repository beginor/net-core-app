using Beginor.NetCoreApp.Models;

#nullable disable

namespace Beginor.NetCoreApp.Data.Entities;

partial class AppStorageEntity {

    public static AppStorageModel ToModel(AppStorageEntity entity) {
        return new AppStorageModel {
            Id = entity.Id.ToString(),
            AliasName = entity.AliasName,
            RootFolder = entity.RootFolder,
            Readonly = entity.Readonly,
            Roles = entity.Roles,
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