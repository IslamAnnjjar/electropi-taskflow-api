using MediatR;
using ElectroPi.TaskFlow.Application.DTOs;
using ElectroPi.TaskFlow.Domain.Enums;

namespace ElectroPi.TaskFlow.Application.Features.Tasks.CreateTask;
public sealed record CreateTaskCommand(
    string Title,
    string? Description,
    DateTime? DueDate,
    Priority Priority,
    Guid ProjectId) : IRequest<TaskDto>;
