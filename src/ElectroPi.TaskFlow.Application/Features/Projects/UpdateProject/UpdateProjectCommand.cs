using MediatR;
using ElectroPi.TaskFlow.Application.DTOs;

namespace ElectroPi.TaskFlow.Application.Features.Projects.UpdateProject;
public sealed record UpdateProjectCommand(Guid Id, string Name, string? Description) : IRequest<ProjectDto>;
