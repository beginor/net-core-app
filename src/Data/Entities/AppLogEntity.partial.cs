using Beginor.NetCoreApp.Models;

#nullable disable

namespace Beginor.NetCoreApp.Data.Entities;

partial class AppLogEntity {

    public static AppLogModel ToModel(AppLogEntity entity) {
        return new AppLogModel {
            Id = entity.Id.ToString(),
            CreatedAt = entity.CreatedAt,
            Thread = entity.Thread,
            Level = entity.Level,
            Logger = entity.Logger,
            Message = entity.Message,
            Exception = entity.Exception,
        };
    }

    // One-way mapping only;
}