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

    public virtual void FromModel(AppClientErrorModel model) {
        // Id is ignored on the way back;
        UserName = model.UserName;
        OccuredAt = model.OccuredAt;
        UserAgent = model.UserAgent;
        Path = model.Path;
        Message = model.Message;
    }

}