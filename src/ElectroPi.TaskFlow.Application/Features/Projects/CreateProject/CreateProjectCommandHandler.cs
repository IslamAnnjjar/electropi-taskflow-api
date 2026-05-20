using MediatR;
using ElectroPi.TaskFlow.Application.Common.Interfaces;
using ElectroPi.TaskFlow.Application.DTOs;
using ElectroPi.TaskFlow.Application.Features.Projects.Common;
using ElectroPi.TaskFlow.Domain.Entities;
using ElectroPi.TaskFlow.Domain.Exceptions;

namespace ElectroPi.TaskFlow.Application.Features.Projects.CreateProject;
public sealed class CreateProjectCommandHandler : IRequestHandler<CreateProjectCommand, ProjectDto>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    public CreateProjectCommandHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }
    public async Task<ProjectDto> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(_currentUser.UserId))
        {
            throw new ForbiddenException();
        }

        var project = new Project
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            CreatedAt = DateTime.UtcNow,
            UserId = _currentUser.UserId,
        };

        _db.Projects.Add(project);
        await _db.SaveChangesAsync(cancellationToken);

        return ProjectMapper.ToDto(project);
    }
}
