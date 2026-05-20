using MediatR;
using ElectroPi.TaskFlow.Application.Common.Interfaces;
using ElectroPi.TaskFlow.Application.DTOs;
using ElectroPi.TaskFlow.Application.Features.Projects.Common;

namespace ElectroPi.TaskFlow.Application.Features.Projects.UpdateProject;
public sealed class UpdateProjectCommandHandler : IRequestHandler<UpdateProjectCommand, ProjectDto>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    public UpdateProjectCommandHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }
    public async Task<ProjectDto> Handle(UpdateProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await ProjectAuthorization.LoadOwnedAsync(
            _db,
            _currentUser,
            request.Id,
            includeTasks: true,
            cancellationToken);

        project.Name = request.Name;
        project.Description = request.Description;

        await _db.SaveChangesAsync(cancellationToken);

        return ProjectMapper.ToDto(project);
    }
}
