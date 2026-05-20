using MediatR;
using ElectroPi.TaskFlow.Application.DTOs;
using DomainTaskStatus = ElectroPi.TaskFlow.Domain.Enums.TaskStatus;

namespace ElectroPi.TaskFlow.Application.Features.Tasks.UpdateTaskStatus;
public sealed record UpdateTaskStatusCommand(Guid Id, DomainTaskStatus Status) : IRequest<TaskDto>;
