using ElectroPi.TaskFlow.Application.DTOs;
using ElectroPi.TaskFlow.Domain.Entities;

namespace ElectroPi.TaskFlow.Application.Features.Projects.Common;
internal static class ProjectMapper
{
    public static ProjectDto ToDto(Project project) => new()
    {
        Id = project.Id,
        Name = project.Name,
        Description = project.Description,
        CreatedAt = project.CreatedAt,
        TaskCount = project.Tasks?.Count ?? 0,
    };
}
