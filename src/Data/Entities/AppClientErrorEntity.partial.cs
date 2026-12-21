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

    public static AppClientErrorEntity FromModel(AppClientErrorModel source, AppClientErrorEntity origin = null) {
        var entity = origin ?? new AppClientErrorEntity();
        // Id is ignored on the way back;
        entity.UserName = source.UserName;
        entity.OccuredAt = source.OccuredAt;
        entity.UserAgent = source.UserAgent;
        entity.Path = source.Path;
        entity.Message = source.Message;
        return entity;
    }

}