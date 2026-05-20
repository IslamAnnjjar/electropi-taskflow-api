using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ElectroPi.TaskFlow.API.Routing;
using ElectroPi.TaskFlow.Application.Common;
using ElectroPi.TaskFlow.Application.Common.Wrappers;
using ElectroPi.TaskFlow.Application.DTOs;
using ElectroPi.TaskFlow.Application.Features.Tasks.CreateTask;
using ElectroPi.TaskFlow.Application.Features.Tasks.DeleteTask;
using ElectroPi.TaskFlow.Application.Features.Tasks.GetTasksByProject;
using ElectroPi.TaskFlow.Application.Features.Tasks.UpdateTaskStatus;
using DomainTaskStatus = ElectroPi.TaskFlow.Domain.Enums.TaskStatus;

namespace ElectroPi.TaskFlow.API.Controllers.V1;

[ApiVersion(ApiRoutes.V1.ApiVersion)]
[Authorize]
[Route(ApiRoutes.V1.Tasks.Controller)]
public sealed class TasksController : ApiControllerBase
{
    [HttpGet(ApiRoutes.V1.Tasks.ByProject)]
    [ProducesResponseType(typeof(PaginatedResponse<TaskDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PaginatedResponse<TaskDto>>> GetByProject(
        Guid projectId,
        [FromQuery] int page = PaginationDefaults.DefaultPage,
        [FromQuery] int pageSize = PaginationDefaults.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        var result = await Mediator.Send(
            new GetTasksByProjectQuery(projectId, page, pageSize),
            cancellationToken);
        return Ok(result);
    }

    [HttpPost(ApiRoutes.V1.Tasks.List)]
    [ProducesResponseType(typeof(ApiResponse<TaskDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<TaskDto>>> Create(
        [FromBody] CreateTaskCommand command,
        CancellationToken cancellationToken)
    {
        var task = await Mediator.Send(command, cancellationToken);
        return StatusCode(
            StatusCodes.Status201Created,
            ApiResponse<TaskDto>.Ok(task, "Task created."));
    }

    [HttpPatch(ApiRoutes.V1.Tasks.ByIdStatus)]
    [ProducesResponseType(typeof(ApiResponse<TaskDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<TaskDto>>> UpdateStatus(
        Guid id,
        [FromBody] UpdateTaskStatusPayload payload,
        CancellationToken cancellationToken)
    {
        var task = await Mediator.Send(new UpdateTaskStatusCommand(id, payload.Status), cancellationToken);
        return Ok(ApiResponse<TaskDto>.Ok(task, "Task status updated."));
    }

    [HttpDelete(ApiRoutes.V1.Tasks.ById)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await Mediator.Send(new DeleteTaskCommand(id), cancellationToken);
        return NoContent();
    }

    public sealed record UpdateTaskStatusPayload(DomainTaskStatus Status);
}
