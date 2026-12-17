using Beginor.NetCoreApp.Models;

#nullable disable

namespace Beginor.NetCoreApp.Data.Entities;

partial class AppClientErrorEntity {

    public virtual AppClientErrorModel ToModel() {
        return new AppClientErrorModel {
            Id = Id.ToString(),
            UserName = UserName,
            OccuredAt = OccuredAt,
            UserAgent = UserAgent,
            Path = Path,
            Message = Message,
        };
    }

    public static void FromModel(AppClientErrorEntity entity, AppClientErrorModel model) {
        // Id is ignored on the way back;
        entity.UserName = model.UserName;
        entity.OccuredAt = model.OccuredAt;
        entity.UserAgent = model.UserAgent;
        entity.Path = model.Path;
        entity.Message = model.Message;
    }

}