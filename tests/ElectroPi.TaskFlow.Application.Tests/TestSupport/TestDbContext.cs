using ElectroPi.TaskFlow.Application.Common.Interfaces;
using ElectroPi.TaskFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ElectroPi.TaskFlow.Application.Tests.TestSupport;

internal sealed class TestDbContext : DbContext, IApplicationDbContext
{
    public TestDbContext(DbContextOptions<TestDbContext> options) : base(options)
    {
    }

    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectTask> Tasks => Set<ProjectTask>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<Project>(b =>
        {
            b.HasKey(p => p.Id);
            b.Property(p => p.Name).IsRequired().HasMaxLength(200);
            b.Property(p => p.UserId).IsRequired();
            b.HasMany(p => p.Tasks).WithOne(t => t.Project).HasForeignKey(t => t.ProjectId);
            b.Ignore(p => p.User);
        });

        builder.Entity<ProjectTask>(b =>
        {
            b.HasKey(t => t.Id);
            b.Property(t => t.Title).IsRequired().HasMaxLength(200);
        });
    }
}
