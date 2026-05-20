using MediatR;
using ElectroPi.TaskFlow.Application.Common;
using ElectroPi.TaskFlow.Application.Common.Wrappers;
using ElectroPi.TaskFlow.Application.DTOs;

namespace ElectroPi.TaskFlow.Application.Features.Projects.GetAllProjects;

public sealed record GetAllProjectsQuery(
    int Page = PaginationDefaults.DefaultPage,
    int PageSize = PaginationDefaults.DefaultPageSize) : IRequest<PaginatedResponse<ProjectDto>>;
