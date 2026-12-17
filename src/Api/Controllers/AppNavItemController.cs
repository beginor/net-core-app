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

/// <summary>导航节点（菜单）服务接口</summary>
[Route("api/nav-items")]
[ApiController]
public class AppNavItemController(
    ILogger<AppNavItemController> logger,
    IAppNavItemRepository repository
) : Controller {

    protected override void Dispose(bool disposing) {
        if (disposing) {
            // disable managed resource here;
        }
        base.Dispose(disposing);
    }

    /// <summary> 创建 导航节点（菜单）  </summary>
    /// <response code="200">创建 导航节点（菜单） 成功</response>
    /// <response code="500">服务器内部错误</response>
    [HttpPost("")]
    [Authorize("app_nav_items.create")]
    public async Task<ActionResult<ResponseModel<AppNavItemModel>>> Create(
        [FromBody]AppNavItemModel model,
        CancellationToken token = default
    ) {
        try {
            var result = await repository.SaveAsync(model, User, token);
            return new ResponseModel<AppNavItemModel> { Data = result };
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not save {model.ToJson()} to app_nav_items.");
            return this.InternalServerError(ex);
        }
    }

    /// <summary>删除 导航节点（菜单） </summary>
    /// <response code="204">删除 导航节点（菜单） 成功</response>
    /// <response code="500">服务器内部错误</response>
    [HttpDelete("{id:long}")]
    [ProducesResponseType(204)]
    [Authorize("app_nav_items.delete")]
    public async Task<ActionResult> Delete(
        long id,
        CancellationToken token = default
    ) {
        try {
            await repository.DeleteAsync(id, User, token);
            return NoContent();
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not delete app_nav_items by id {id} .");
            return this.InternalServerError(ex);
        }
    }

    /// <summary>搜索 导航节点（菜单） ， 分页返回结果</summary>
    /// <response code="200">成功, 分页返回结果</response>
    /// <response code="500">服务器内部错误</response>
    [HttpGet("")]
    [Authorize("app_nav_items.read")]
    public async Task<ActionResult<PaginatedResponseModel<AppNavItemModel>>> GetAll(
        [FromQuery]AppNavItemSearchModel model,
        CancellationToken token = default
    ) {
        try {
            var result = await repository.SearchAsync(model, token);
            return result;
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not search app_nav_items with {model.ToJson()}.");
            return this.InternalServerError(ex);
        }
    }

    /// <summary>
    /// 获取指定的 导航节点（菜单）
    /// </summary>
    /// <response code="200">返回 导航节点（菜单） 信息</response>
    /// <response code="404"> 导航节点（菜单） 不存在</response>
    /// <response code="500">服务器内部错误</response>
    [HttpGet("{id:long}")]
    [Authorize("app_nav_items.read_by_id")]
    public async Task<ActionResult<ResponseModel<AppNavItemModel>>> GetById(
        long id,
        CancellationToken token = default
    ) {
        try {
            var result = await repository.GetByIdAsync(id, token);
            if (result == null) {
                return NotFound();
            }
            return new ResponseModel<AppNavItemModel> { Data = result };
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not get app_nav_items by id {id}.");
            return this.InternalServerError(ex);
        }
    }

    /// <summary>
    /// 更新 导航节点（菜单）
    /// </summary>
    /// <response code="200">更新成功，返回 导航节点（菜单） 信息</response>
    /// <response code="404"> 导航节点（菜单） 不存在</response>
    /// <response code="500">服务器内部错误</response>
    [HttpPut("{id:long}")]
    [Authorize("app_nav_items.update")]
    public async Task<ActionResult<ResponseModel<AppNavItemModel>>> Update(
        [FromRoute]long id,
        [FromBody]AppNavItemModel model,
        CancellationToken token = default
    ) {
        try {
            var exists = await repository.ExistAsync(id, token);
            if (!exists) {
                return NotFound();
            }
            model.Id = id.ToString();
            var result = await repository.UpdateAsync(id, model, User, token);
            return new ResponseModel<AppNavItemModel> { Data = result };
        }
        catch (Exception ex) {
            logger.LogError(ex, $"Can not update app_nav_items by {id} with {model.ToJson()} .");
            return this.InternalServerError(ex);
        }
    }

}
