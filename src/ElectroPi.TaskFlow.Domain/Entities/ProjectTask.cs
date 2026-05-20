using ElectroPi.TaskFlow.Domain.Enums;
using DomainTaskStatus = ElectroPi.TaskFlow.Domain.Enums.TaskStatus;

namespace ElectroPi.TaskFlow.Domain.Entities;
public class ProjectTask
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DomainTaskStatus Status { get; set; } = DomainTaskStatus.Todo;
    public DateTime? DueDate { get; set; }
    public Priority Priority { get; set; } = Priority.Medium;
    public Guid ProjectId { get; set; }
    public Project? Project { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
