using MediatR;
using Microsoft.EntityFrameworkCore;
using ElectroPi.TaskFlow.Application.Common.Interfaces;
using ElectroPi.TaskFlow.Application.Common.Wrappers;
using ElectroPi.TaskFlow.Application.DTOs;
using ElectroPi.TaskFlow.Application.Features.Projects.Common;

namespace ElectroPi.TaskFlow.Application.Features.Tasks.GetTasksByProject;

public sealed class GetTasksByProjectQueryHandler
    : IRequestHandler<GetTasksByProjectQuery, PaginatedResponse<TaskDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public GetTasksByProjectQueryHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<PaginatedResponse<TaskDto>> Handle(
        GetTasksByProjectQuery request,
        CancellationToken cancellationToken)
    {
        _ = await ProjectAuthorization.LoadOwnedAsync(
            _db,
            _currentUser,
            request.ProjectId,
            includeTasks: false,
            cancellationToken);

        var query = _db.Tasks
            .AsNoTracking()
            .Where(t => t.ProjectId == request.ProjectId);

        var totalCount = await query.LongCountAsync(cancellationToken);

        var items = await query
            .OrderBy(t => t.Status)
            .ThenByDescending(t => t.Priority)
            .ThenBy(t => t.DueDate)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(t => new TaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                DueDate = t.DueDate,
                Priority = t.Priority,
                ProjectId = t.ProjectId,
                CreatedAt = t.CreatedAt,
            })
            .ToListAsync(cancellationToken);

        return PaginatedResponse<TaskDto>.Ok(items, request.Page, request.PageSize, totalCount);
    }
}
