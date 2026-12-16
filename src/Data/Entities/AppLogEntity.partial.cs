using Beginor.NetCoreApp.Models;

#nullable disable

namespace Beginor.NetCoreApp.Data.Entities;

partial class AppLogEntity {

    public virtual AppLogModel ToModel() {
        return new AppLogModel {
            Id = Id.ToString(),
            CreatedAt = CreatedAt,
            Thread = Thread,
            Level = Level,
            Logger = Logger,
            Message = Message,
            Exception = Exception,
        };
    }

    // One-way mapping only;
}
