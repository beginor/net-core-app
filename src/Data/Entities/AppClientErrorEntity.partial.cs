using Beginor.NetCoreApp.Models;

#nullable disable

namespace Beginor.NetCoreApp.Data.Entities;

partial class AppClientErrorEntity {

    public static AppClientErrorModel ToModel(AppClientErrorEntity entity) {
        return new AppClientErrorModel {
            Id = entity.Id.ToString(),
            UserName = entity.UserName,
            OccuredAt = entity.OccuredAt,
            UserAgent = entity.UserAgent,
            Path = entity.Path,
            Message = entity.Message,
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