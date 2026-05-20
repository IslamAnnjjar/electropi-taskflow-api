using MediatR;
using ElectroPi.TaskFlow.Application.DTOs;

namespace ElectroPi.TaskFlow.Application.Features.Projects.CreateProject;
public sealed record CreateProjectCommand(string Name, string? Description) : IRequest<ProjectDto>;
