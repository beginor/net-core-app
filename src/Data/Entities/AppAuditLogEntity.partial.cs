using Beginor.NetCoreApp.Models;

#nullable disable

namespace Beginor.NetCoreApp.Data.Entities;

partial class AppAuditLogEntity {

    public static AppAuditLogModel ToModel(AppAuditLogEntity entity) {
        return new AppAuditLogModel {
            Id = entity.Id.ToString(),
            Ip = entity.Ip,
            HostName = entity.HostName,
            RequestPath = entity.RequestPath,
            RequestMethod = entity.RequestMethod,
            UserName = entity.UserName,
            StartAt = entity.StartAt,
            Duration = entity.Duration,
            ResponseCode = entity.ResponseCode,
            ControllerName = entity.ControllerName,
            ActionName = entity.ActionName,
            Description = entity.Description,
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