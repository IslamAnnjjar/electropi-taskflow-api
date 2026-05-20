using MediatR;
using ElectroPi.TaskFlow.Application.Common.Interfaces;
using ElectroPi.TaskFlow.Application.Features.Projects.Common;

namespace ElectroPi.TaskFlow.Application.Features.Projects.DeleteProject;
public sealed class DeleteProjectCommandHandler : IRequestHandler<DeleteProjectCommand, Unit>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    public DeleteProjectCommandHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }
    public async Task<Unit> Handle(DeleteProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await ProjectAuthorization.LoadOwnedAsync(
            _db,
            _currentUser,
            request.Id,
            includeTasks: false,
            cancellationToken);

        _db.Projects.Remove(project);
        await _db.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
