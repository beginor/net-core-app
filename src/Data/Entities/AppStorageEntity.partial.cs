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

    public static AppStorageEntity FromModel(AppStorageModel source, AppStorageEntity origin = null) {
        var entity = origin ?? new AppStorageEntity();
        if (origin == null && !string.IsNullOrEmpty(source.Id) && long.TryParse(source.Id, out var id)) {
            entity.Id = id;
        }
        entity.AliasName = source.AliasName;
        entity.RootFolder = source.RootFolder;
        entity.Readonly = source.Readonly;
        entity.Roles = source.Roles;
        return entity;
    }

}