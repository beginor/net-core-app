using Beginor.NetCoreApp.Models;

#nullable disable

namespace Beginor.NetCoreApp.Data.Entities;

partial class AppAuditLogEntity {

    public virtual AppAuditLogModel ToModel() {
        return new AppAuditLogModel {
            Id = Id.ToString(),
            Ip = Ip,
            HostName = HostName,
            RequestPath = RequestPath,
            RequestMethod = RequestMethod,
            UserName = UserName,
            StartAt = StartAt,
            Duration = Duration,
            ResponseCode = ResponseCode,
            ControllerName = ControllerName,
            ActionName = ActionName,
            Description = Description,
        };
    }

    public static void FromModel(AppAuditLogEntity entity, AppAuditLogModel model) {
        // Id is ignored on the way back;
        entity.Ip = model.Ip;
        entity.HostName = model.HostName;
        entity.RequestPath = model.RequestPath;
        entity.RequestMethod = model.RequestMethod;
        entity.UserName = model.UserName;
        entity.StartAt = model.StartAt;
        entity.Duration = model.Duration;
        entity.ResponseCode = model.ResponseCode;
        entity.ControllerName = model.ControllerName;
        entity.ActionName = model.ActionName;
        entity.Description = model.Description;
    }

}