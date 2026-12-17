using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Beginor.AppFx.Api;
using Beginor.AppFx.Core;
using Beginor.NetCoreApp.Data.Repositories;
using Beginor.NetCoreApp.Models;

namespace Beginor.NetCoreApp.Api.Controllers;

/// <summary>审计日志服务接口</summary>
[Route("api/audit-logs")]
[ApiController]
public class AppAuditLogController(
    ILogger<AppAuditLogController> logger,
    IAppAuditLogRepository repository
) : Controller {

    protected override void Dispose(bool disposing) {
        if (disposing) {
            // disable managed resource here;
        }
        base.Dispose(disposing);
    }

    /// <summary> 创建 审计日志  </summary>
    /// <response code="200">创建 审计日志 成功</response>
    /// <response code="500">服务器内部错误</response>
    [HttpPost("")]
    [Authorize("app_audit_logs.create")]
    public async Task<ActionResult<ResponseModel<AppAuditLogModel>>> Create(
        [FromBody]AppAuditLogModel model,
        CancellationToken token = default
    ) {
        try {
            var result = await repository.SaveAsync(model, token);
            return new ResponseModel<AppAuditLogModel> { Data = result };
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not save {model.ToJson()} to app_audit_logs.");
            return this.InternalServerError(ex);
        }
    }

    /// <summary>搜索 审计日志 ， 分页返回结果</summary>
    /// <response code="200">成功, 分页返回结果</response>
    /// <response code="500">服务器内部错误</response>
    [HttpGet("")]
    [Authorize("app_audit_logs.read")]
    public async Task<ActionResult<PaginatedResponseModel<AppAuditLogModel>>> GetAll(
        [FromQuery]AppAuditLogSearchModel model,
        CancellationToken token = default
    ) {
        try {
            var result = await repository.SearchAsync(model, token);
            return result;
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not search app_audit_logs with {model.ToJson()}.");
            return this.InternalServerError(ex);
        }
    }

    /// <summary>
    /// 获取指定的 审计日志
    /// </summary>
    /// <response code="200">返回 审计日志 信息</response>
    /// <response code="404"> 审计日志 不存在</response>
    /// <response code="500">服务器内部错误</response>
    [HttpGet("{id:long}")]
    [Authorize("app_audit_logs.read_by_id")]
    public async Task<ActionResult<ResponseModel<AppAuditLogModel>>> GetById(long id, CancellationToken token = default) {
        try {
            var result = await repository.GetByIdAsync(id, token);
            if (result == null) {
                return NotFound();
            }
            return new ResponseModel<AppAuditLogModel> { Data = result };
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not get app_audit_logs by id {id}.");
            return this.InternalServerError(ex);
        }
    }

}
