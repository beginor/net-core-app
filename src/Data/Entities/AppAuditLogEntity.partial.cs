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

    public static AppAuditLogEntity FromModel(AppAuditLogModel source, AppAuditLogEntity origin = null) {
        var entity = origin ?? new AppAuditLogEntity();
        // Id is ignored on the way back;
        entity.Ip = source.Ip;
        entity.HostName = source.HostName;
        entity.RequestPath = source.RequestPath;
        entity.RequestMethod = source.RequestMethod;
        entity.UserName = source.UserName;
        entity.StartAt = source.StartAt;
        entity.Duration = source.Duration;
        entity.ResponseCode = source.ResponseCode;
        entity.ControllerName = source.ControllerName;
        entity.ActionName = source.ActionName;
        entity.Description = source.Description;
        return entity;
    }

}