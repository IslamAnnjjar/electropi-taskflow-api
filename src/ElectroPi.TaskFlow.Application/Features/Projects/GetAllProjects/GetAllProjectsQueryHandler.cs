using MediatR;
using Microsoft.EntityFrameworkCore;
using ElectroPi.TaskFlow.Application.Common.Interfaces;
using ElectroPi.TaskFlow.Application.Common.Wrappers;
using ElectroPi.TaskFlow.Application.DTOs;
using ElectroPi.TaskFlow.Domain.Exceptions;

namespace ElectroPi.TaskFlow.Application.Features.Projects.GetAllProjects;

public sealed class GetAllProjectsQueryHandler : IRequestHandler<GetAllProjectsQuery, PaginatedResponse<ProjectDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public GetAllProjectsQueryHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<PaginatedResponse<ProjectDto>> Handle(
        GetAllProjectsQuery request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(_currentUser.UserId))
        {
            throw new ForbiddenException();
        }

        var userId = _currentUser.UserId;

        var query = _db.Projects
            .AsNoTracking()
            .Where(p => p.UserId == userId);

        var totalCount = await query.LongCountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(p => new ProjectDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                CreatedAt = p.CreatedAt,
                TaskCount = p.Tasks.Count,
            })
            .ToListAsync(cancellationToken);

        return PaginatedResponse<ProjectDto>.Ok(items, request.Page, request.PageSize, totalCount);
    }
}
