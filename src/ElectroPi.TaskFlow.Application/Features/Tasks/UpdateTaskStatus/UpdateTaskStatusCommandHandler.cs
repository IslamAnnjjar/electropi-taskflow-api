using MediatR;
using ElectroPi.TaskFlow.Application.Common.Interfaces;
using ElectroPi.TaskFlow.Application.DTOs;
using ElectroPi.TaskFlow.Application.Features.Tasks.Common;

namespace ElectroPi.TaskFlow.Application.Features.Tasks.UpdateTaskStatus;
public sealed class UpdateTaskStatusCommandHandler : IRequestHandler<UpdateTaskStatusCommand, TaskDto>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    public UpdateTaskStatusCommandHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }
    public async Task<TaskDto> Handle(UpdateTaskStatusCommand request, CancellationToken cancellationToken)
    {
        var task = await TaskAuthorization.LoadOwnedAsync(_db, _currentUser, request.Id, cancellationToken);

        task.Status = request.Status;
        await _db.SaveChangesAsync(cancellationToken);

        return TaskMapper.ToDto(task);
    }
}
