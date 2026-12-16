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

    public virtual void FromModel(AppStorageModel model) {
        if (!string.IsNullOrEmpty(model.Id) && long.TryParse(model.Id, out var id)) {
            Id = id;
        }
        AliasName = model.AliasName;
        RootFolder = model.RootFolder;
        Readonly = model.Readonly;
        Roles = model.Roles;
    }

}