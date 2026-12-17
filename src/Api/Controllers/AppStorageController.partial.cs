using System;
using System.Threading;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging;
using Beginor.AppFx.Api;
using Beginor.AppFx.Core;
using Beginor.NetCoreApp.Common;
using Beginor.NetCoreApp.Models;
using Beginor.NetCoreApp.Data.Repositories;

namespace Beginor.NetCoreApp.Api.Controllers;

partial class AppStorageController {

    [HttpGet("{alias}/browse")]
    [Authorize("app_storages.read_folder_content")]
    public async Task<ActionResult<ResponseModel<AppStorageBrowseModel>>> GetFolderContent(
        string alias,
        string path = "/",
        string filter = "*.*",
        CancellationToken token = default
    ) {
        try {
            var model = await repository.GetFolderContentAsync(
                new AppStorageBrowseModel {
                    Alias = alias,
                    Path = path.TrimStartDirectorySeparatorChar(),
                    Filter = filter
                },
                token
            );
            if (model == null) {
                return NotFound();
            }
            return new ResponseModel<AppStorageBrowseModel> { Data = model };
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not get folder content for {alias}:{path}, {filter} .", ex);
            return this.InternalServerError(ex);
        }
    }

    [HttpGet("{alias}/file")]
    [Authorize("app_storages.read_file_content")]
    public async Task<ActionResult> GetFileContent(
        string alias,
        string path,
        CancellationToken token = default
    ) {
        if (path.IsNullOrEmpty()) {
            return BadRequest("path is null!");
        }
        try {
            var stream = await repository.GetFileContentAsync(
                alias,
                path.TrimStartDirectorySeparatorChar(),
                token
            );
            if (stream == null) {
                return NotFound();
            }
            if (!contentTypeProvider.TryGetContentType(path, out var contentType)) {
                contentType = "application/octet-stream";
            };
            return File(stream, contentType, false);
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not get file content for {alias}:{path} .", ex);
            return this.InternalServerError(ex);
        }
    }
}
