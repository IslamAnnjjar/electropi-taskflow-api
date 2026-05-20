using MediatR;

namespace ElectroPi.TaskFlow.Application.Features.Tasks.DeleteTask;
public sealed record DeleteTaskCommand(Guid Id) : IRequest<Unit>;
