using MediatR;
using ElectroPi.TaskFlow.Application.DTOs;

namespace ElectroPi.TaskFlow.Application.Features.Projects.GetProjectById;
public sealed record GetProjectByIdQuery(Guid Id) : IRequest<ProjectDto>;
