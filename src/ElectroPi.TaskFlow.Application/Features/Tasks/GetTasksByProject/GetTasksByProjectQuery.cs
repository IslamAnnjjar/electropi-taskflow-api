using MediatR;
using ElectroPi.TaskFlow.Application.Common;
using ElectroPi.TaskFlow.Application.Common.Wrappers;
using ElectroPi.TaskFlow.Application.DTOs;

namespace ElectroPi.TaskFlow.Application.Features.Tasks.GetTasksByProject;

public sealed record GetTasksByProjectQuery(
    Guid ProjectId,
    int Page = PaginationDefaults.DefaultPage,
    int PageSize = PaginationDefaults.DefaultPageSize) : IRequest<PaginatedResponse<TaskDto>>;
