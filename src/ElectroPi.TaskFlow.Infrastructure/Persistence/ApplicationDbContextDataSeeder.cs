using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ElectroPi.TaskFlow.Domain.Entities;
using ElectroPi.TaskFlow.Domain.Enums;
using ElectroPi.TaskFlow.Infrastructure.Identity;
using DomainTaskStatus = ElectroPi.TaskFlow.Domain.Enums.TaskStatus;

namespace ElectroPi.TaskFlow.Infrastructure.Persistence;

public static class ApplicationDbContextDataSeeder
{
    public const string DemoEmail = "demo@electropi.test";
    public const string DemoPassword = "Passw0rd!";

    public static async Task SeedDemoDataAsync(IServiceProvider services)
    {
        var logger = services
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger(typeof(ApplicationDbContextDataSeeder));

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var dbContext = services.GetRequiredService<ApplicationDbContext>();

        var demoUser = await EnsureDemoUserAsync(userManager, logger);
        if (demoUser is null)
        {
            return;
        }

        var hasProjects = await dbContext.Projects
            .AsNoTracking()
            .AnyAsync(p => p.UserId == demoUser.Id);

        if (hasProjects)
        {
            return;
        }

        var projects = BuildDemoProjects(demoUser.Id);
        dbContext.Projects.AddRange(projects);
        await dbContext.SaveChangesAsync();

        logger.LogInformation(
            "Seeded demo data: user {Email} with {ProjectCount} projects and {TaskCount} tasks.",
            DemoEmail,
            projects.Count,
            projects.Sum(p => p.Tasks.Count));
    }

    private static async Task<ApplicationUser?> EnsureDemoUserAsync(
        UserManager<ApplicationUser> userManager,
        ILogger logger)
    {
        var existing = await userManager.FindByEmailAsync(DemoEmail);
        if (existing is not null)
        {
            return existing;
        }

        var user = new ApplicationUser
        {
            UserName = DemoEmail,
            Email = DemoEmail,
            EmailConfirmed = true,
            CreatedAt = DateTime.UtcNow,
        };

        var createResult = await userManager.CreateAsync(user, DemoPassword);
        if (!createResult.Succeeded)
        {
            logger.LogWarning(
                "Failed to create demo user {Email}: {Errors}",
                DemoEmail,
                string.Join("; ", createResult.Errors.Select(e => e.Description)));
            return null;
        }

        await userManager.AddToRoleAsync(user, Roles.User);
        return user;
    }

    private static List<Project> BuildDemoProjects(string userId)
    {
        var now = DateTime.UtcNow;

        var websiteRevamp = new Project
        {
            Name = "Website Revamp",
            Description = "Q4 marketing initiative — new landing page and pricing tiers.",
            UserId = userId,
            CreatedAt = now.AddDays(-7),
            Tasks = new List<ProjectTask>
            {
                new()
                {
                    Title = "Draft new landing copy",
                    Description = "Hero + 3 value props + CTA.",
                    Status = DomainTaskStatus.Done,
                    Priority = Priority.Medium,
                    DueDate = now.AddDays(-3),
                    CreatedAt = now.AddDays(-7),
                },
                new()
                {
                    Title = "Design pricing table",
                    Description = "3 tiers, monthly/annual toggle.",
                    Status = DomainTaskStatus.InProgress,
                    Priority = Priority.High,
                    DueDate = now.AddDays(4),
                    CreatedAt = now.AddDays(-5),
                },
                new()
                {
                    Title = "Implement landing page in Next.js",
                    Description = null,
                    Status = DomainTaskStatus.Todo,
                    Priority = Priority.High,
                    DueDate = now.AddDays(10),
                    CreatedAt = now.AddDays(-2),
                },
                new()
                {
                    Title = "Set up analytics events",
                    Description = "Hero view, pricing click, sign-up click.",
                    Status = DomainTaskStatus.Todo,
                    Priority = Priority.Low,
                    DueDate = null,
                    CreatedAt = now.AddDays(-1),
                },
            },
        };

        var internalTools = new Project
        {
            Name = "Internal Tools",
            Description = "Reduce manual ops work for the support team.",
            UserId = userId,
            CreatedAt = now.AddDays(-2),
            Tasks = new List<ProjectTask>
            {
                new()
                {
                    Title = "Refund tool: bulk CSV import",
                    Description = "Validate rows, dry-run mode, audit trail.",
                    Status = DomainTaskStatus.InProgress,
                    Priority = Priority.High,
                    DueDate = now.AddDays(7),
                    CreatedAt = now.AddDays(-2),
                },
                new()
                {
                    Title = "Customer search by phone number",
                    Description = null,
                    Status = DomainTaskStatus.Todo,
                    Priority = Priority.Medium,
                    DueDate = null,
                    CreatedAt = now.AddDays(-1),
                },
            },
        };

        return new List<Project> { websiteRevamp, internalTools };
    }
}
