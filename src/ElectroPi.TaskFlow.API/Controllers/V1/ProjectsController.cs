using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ElectroPi.TaskFlow.API.Routing;
using ElectroPi.TaskFlow.Application.Common;
using ElectroPi.TaskFlow.Application.Common.Wrappers;
using ElectroPi.TaskFlow.Application.DTOs;
using ElectroPi.TaskFlow.Application.Features.Projects.CreateProject;
using ElectroPi.TaskFlow.Application.Features.Projects.DeleteProject;
using ElectroPi.TaskFlow.Application.Features.Projects.GetAllProjects;
using ElectroPi.TaskFlow.Application.Features.Projects.GetProjectById;
using ElectroPi.TaskFlow.Application.Features.Projects.UpdateProject;

namespace ElectroPi.TaskFlow.API.Controllers.V1;

[ApiVersion(ApiRoutes.V1.ApiVersion)]
[Authorize]
[Route(ApiRoutes.V1.Projects.Controller)]
public sealed class ProjectsController : ApiControllerBase
{
    [HttpGet(ApiRoutes.V1.Projects.List)]
    [ProducesResponseType(typeof(PaginatedResponse<ProjectDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PaginatedResponse<ProjectDto>>> GetAll(
        [FromQuery] int page = PaginationDefaults.DefaultPage,
        [FromQuery] int pageSize = PaginationDefaults.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        var result = await Mediator.Send(new GetAllProjectsQuery(page, pageSize), cancellationToken);
        return Ok(result);
    }

    [HttpGet(ApiRoutes.V1.Projects.ById)]
    [ProducesResponseType(typeof(ApiResponse<ProjectDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ProjectDto>>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var project = await Mediator.Send(new GetProjectByIdQuery(id), cancellationToken);
        return Ok(ApiResponse<ProjectDto>.Ok(project));
    }

    [HttpPost(ApiRoutes.V1.Projects.List)]
    [ProducesResponseType(typeof(ApiResponse<ProjectDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<ProjectDto>>> Create(
        [FromBody] CreateProjectCommand command,
        CancellationToken cancellationToken)
    {
        var project = await Mediator.Send(command, cancellationToken);
        return CreatedAtAction(
            nameof(GetById),
            new { id = project.Id, version = ApiRoutes.V1.ApiVersion },
            ApiResponse<ProjectDto>.Ok(project, "Project created."));
    }

    [HttpPut(ApiRoutes.V1.Projects.ById)]
    [ProducesResponseType(typeof(ApiResponse<ProjectDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ProjectDto>>> Update(
        Guid id,
        [FromBody] UpdateProjectCommand command,
        CancellationToken cancellationToken)
    {
        if (id != command.Id)
        {
            return BadRequest(ApiResponse<object>.Fail("Route id does not match payload id."));
        }

        var project = await Mediator.Send(command, cancellationToken);
        return Ok(ApiResponse<ProjectDto>.Ok(project, "Project updated."));
    }

    [HttpDelete(ApiRoutes.V1.Projects.ById)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await Mediator.Send(new DeleteProjectCommand(id), cancellationToken);
        return NoContent();
    }
}
