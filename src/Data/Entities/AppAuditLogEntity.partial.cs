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

    public virtual void FromModel(AppAuditLogModel model) {
        // Id is ignored on the way back;
        Ip = model.Ip;
        HostName = model.HostName;
        RequestPath = model.RequestPath;
        RequestMethod = model.RequestMethod;
        UserName = model.UserName;
        StartAt = model.StartAt;
        Duration = model.Duration;
        ResponseCode = model.ResponseCode;
        ControllerName = model.ControllerName;
        ActionName = model.ActionName;
        Description = model.Description;
    }

}