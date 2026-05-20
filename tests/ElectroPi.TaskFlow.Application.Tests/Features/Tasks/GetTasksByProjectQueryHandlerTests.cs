using ElectroPi.TaskFlow.Application.Features.Tasks.GetTasksByProject;
using ElectroPi.TaskFlow.Application.Tests.TestSupport;
using ElectroPi.TaskFlow.Domain.Entities;
using ElectroPi.TaskFlow.Domain.Enums;
using FluentAssertions;
using Xunit;
using DomainTaskStatus = ElectroPi.TaskFlow.Domain.Enums.TaskStatus;

namespace ElectroPi.TaskFlow.Application.Tests.Features.Tasks;

public class GetTasksByProjectQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsPaginatedTasks_ForOwnedProject()
    {
        await using var db = TestFactory.CreateInMemoryDb();
        var projectId = Guid.NewGuid();
        db.Projects.Add(new Project { Id = projectId, Name = "P", UserId = "user-A" });

        for (var i = 0; i < 7; i++)
        {
            db.Tasks.Add(new ProjectTask
            {
                Id = Guid.NewGuid(),
                Title = $"Task-{i}",
                ProjectId = projectId,
                Status = DomainTaskStatus.Todo,
                Priority = Priority.Medium,
            });
        }

        await db.SaveChangesAsync();

        var handler = new GetTasksByProjectQueryHandler(db, TestFactory.CreateCurrentUser("user-A").Object);

        var result = await handler.Handle(
            new GetTasksByProjectQuery(projectId, Page: 2, PageSize: 3),
            CancellationToken.None);

        result.Success.Should().BeTrue();
        result.Page.Should().Be(2);
        result.PageSize.Should().Be(3);
        result.TotalCount.Should().Be(7);
        result.TotalPages.Should().Be(3);
        result.Data.Should().HaveCount(3);
        result.HasPrevious.Should().BeTrue();
        result.HasNext.Should().BeTrue();
    }
}
