using Microsoft.EntityFrameworkCore;
using ElectroPi.TaskFlow.Domain.Entities;

namespace ElectroPi.TaskFlow.Application.Common.Interfaces;
public interface IApplicationDbContext
{
    DbSet<Project> Projects { get; }
    DbSet<ProjectTask> Tasks { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
