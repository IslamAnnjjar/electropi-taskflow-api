using Microsoft.EntityFrameworkCore;
using ElectroPi.TaskFlow.Application.Common.Interfaces;
using ElectroPi.TaskFlow.Domain.Entities;
using ElectroPi.TaskFlow.Domain.Exceptions;

namespace ElectroPi.TaskFlow.Application.Features.Projects.Common;
internal static class ProjectAuthorization
{
    public static async Task<Project> LoadOwnedAsync(
        IApplicationDbContext db,
        ICurrentUserService currentUser,
        Guid projectId,
        bool includeTasks,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(currentUser.UserId))
        {
            throw new ForbiddenException();
        }

        IQueryable<Project> query = db.Projects.AsQueryable();
        if (includeTasks)
        {
            query = query.Include(p => p.Tasks);
        }

        var project = await query
            .FirstOrDefaultAsync(p => p.Id == projectId, cancellationToken)
            ?? throw new NotFoundException(nameof(Project), projectId);

        if (!string.Equals(project.UserId, currentUser.UserId, StringComparison.Ordinal))
        {
            throw new ForbiddenException();
        }

        return project;
    }
}
