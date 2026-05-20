using MediatR;
using ElectroPi.TaskFlow.Application.Common.Interfaces;
using ElectroPi.TaskFlow.Application.DTOs;
using ElectroPi.TaskFlow.Application.Features.Projects.Common;

namespace ElectroPi.TaskFlow.Application.Features.Projects.GetProjectById;
public sealed class GetProjectByIdQueryHandler : IRequestHandler<GetProjectByIdQuery, ProjectDto>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    public GetProjectByIdQueryHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }
    public async Task<ProjectDto> Handle(GetProjectByIdQuery request, CancellationToken cancellationToken)
    {
        var project = await ProjectAuthorization.LoadOwnedAsync(
            _db,
            _currentUser,
            request.Id,
            includeTasks: true,
            cancellationToken);

        return ProjectMapper.ToDto(project);
    }
}
