using MediatR;
using ElectroPi.TaskFlow.Application.Common.Interfaces;
using ElectroPi.TaskFlow.Application.DTOs;
using ElectroPi.TaskFlow.Application.Features.Projects.Common;
using ElectroPi.TaskFlow.Application.Features.Tasks.Common;
using ElectroPi.TaskFlow.Domain.Entities;
using DomainTaskStatus = ElectroPi.TaskFlow.Domain.Enums.TaskStatus;

namespace ElectroPi.TaskFlow.Application.Features.Tasks.CreateTask;
public sealed class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, TaskDto>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    public CreateTaskCommandHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }
    public async Task<TaskDto> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        _ = await ProjectAuthorization.LoadOwnedAsync(
            _db,
            _currentUser,
            request.ProjectId,
            includeTasks: false,
            cancellationToken);

        var task = new ProjectTask
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Description = request.Description,
            DueDate = request.DueDate,
            Priority = request.Priority,
            Status = DomainTaskStatus.Todo,
            ProjectId = request.ProjectId,
            CreatedAt = DateTime.UtcNow,
        };

        _db.Tasks.Add(task);
        await _db.SaveChangesAsync(cancellationToken);

        return TaskMapper.ToDto(task);
    }
}
