using System;
using System.IO;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Beginor.AppFx.Core;

using Beginor.NetCoreApp.Common;
using Beginor.NetCoreApp.Models;

namespace Beginor.NetCoreApp.Data.Repositories;

/// <summary>附件表仓储接口</summary>
public partial interface IAppAttachmentRepository : IDisposable {

    Task<PaginatedResponseModel<AppAttachmentModel>> SearchAsync(
        AppAttachmentSearchModel model,
        CancellationToken token = default
    );

    Task<byte[]> GetThumbnailAsync(long id, CancellationToken token = default);

    Task<AppAttachmentModel> SaveAsync(AppAttachmentModel model, FileInfo file, ClaimsPrincipal user, Thumbnail? thumbnail = null, CancellationToken token = default);

    Task DeleteAsync(long id, CancellationToken token = default);

    Task<AppAttachmentModel?> GetByIdAsync(long id, CancellationToken token = default);

    string GetAttachmentStorageDirectory();

    string GetAttachmentTempDirectory(string userId);

    Task<int> DeleteByBusinessIdAsync(long businessId, CancellationToken token = default);

}
