using Microsoft.EntityFrameworkCore;
using ElectroPi.TaskFlow.Application.Common.Interfaces;
using ElectroPi.TaskFlow.Domain.Entities;
using ElectroPi.TaskFlow.Domain.Exceptions;

namespace ElectroPi.TaskFlow.Application.Features.Tasks.Common;
internal static class TaskAuthorization
{
    public static async Task<ProjectTask> LoadOwnedAsync(
        IApplicationDbContext db,
        ICurrentUserService currentUser,
        Guid taskId,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(currentUser.UserId))
        {
            throw new ForbiddenException();
        }

        var task = await db.Tasks
            .Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.Id == taskId, cancellationToken)
            ?? throw new NotFoundException(nameof(ProjectTask), taskId);

        if (task.Project is null
            || !string.Equals(task.Project.UserId, currentUser.UserId, StringComparison.Ordinal))
        {
            throw new ForbiddenException();
        }

        return task;
    }
}
