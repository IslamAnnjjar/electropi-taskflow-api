using ElectroPi.TaskFlow.Domain.Enums;
using DomainTaskStatus = ElectroPi.TaskFlow.Domain.Enums.TaskStatus;

namespace ElectroPi.TaskFlow.Application.DTOs;
public sealed record TaskDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public DomainTaskStatus Status { get; init; }
    public DateTime? DueDate { get; init; }
    public Priority Priority { get; init; }
    public Guid ProjectId { get; init; }
    public DateTime CreatedAt { get; init; }
}
