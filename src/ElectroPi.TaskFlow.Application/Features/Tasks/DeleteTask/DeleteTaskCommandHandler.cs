using MediatR;
using ElectroPi.TaskFlow.Application.Common.Interfaces;
using ElectroPi.TaskFlow.Application.Features.Tasks.Common;

namespace ElectroPi.TaskFlow.Application.Features.Tasks.DeleteTask;
public sealed class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand, Unit>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    public DeleteTaskCommandHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }
    public async Task<Unit> Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await TaskAuthorization.LoadOwnedAsync(_db, _currentUser, request.Id, cancellationToken);

        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
