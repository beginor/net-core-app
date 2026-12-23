using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Beginor.NetCoreApp.Api.Authorization;

public interface IUserTokenValidator {

    Task<bool> IsTokenAccessValidAsync(
        string userId,
        IEnumerable<string>? roles,
        IEnumerable<string>? privileges,
        CancellationToken token = default
    );

}
