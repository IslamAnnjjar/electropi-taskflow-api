using ElectroPi.TaskFlow.Application.DTOs;
using ElectroPi.TaskFlow.Domain.Entities;

namespace ElectroPi.TaskFlow.Application.Features.Tasks.Common;
internal static class TaskMapper
{
    public static TaskDto ToDto(ProjectTask task) => new()
    {
        Id = task.Id,
        Title = task.Title,
        Description = task.Description,
        Status = task.Status,
        DueDate = task.DueDate,
        Priority = task.Priority,
        ProjectId = task.ProjectId,
        CreatedAt = task.CreatedAt,
    };
}
