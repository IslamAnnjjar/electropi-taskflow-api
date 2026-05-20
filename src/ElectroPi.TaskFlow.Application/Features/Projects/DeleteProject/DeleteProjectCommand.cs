using MediatR;

namespace ElectroPi.TaskFlow.Application.Features.Projects.DeleteProject;
public sealed record DeleteProjectCommand(Guid Id) : IRequest<Unit>;
