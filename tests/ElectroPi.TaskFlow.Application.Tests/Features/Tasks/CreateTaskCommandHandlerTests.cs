using ElectroPi.TaskFlow.Application.Features.Tasks.CreateTask;
using ElectroPi.TaskFlow.Application.Tests.TestSupport;
using ElectroPi.TaskFlow.Domain.Entities;
using ElectroPi.TaskFlow.Domain.Enums;
using ElectroPi.TaskFlow.Domain.Exceptions;
using FluentAssertions;
using Xunit;
using DomainTaskStatus = ElectroPi.TaskFlow.Domain.Enums.TaskStatus;

namespace ElectroPi.TaskFlow.Application.Tests.Features.Tasks;

public class CreateTaskCommandHandlerTests
{
    [Fact]
    public async Task Handle_CreatesTask_WhenProjectOwnedByCurrentUser()
    {
        await using var db = TestFactory.CreateInMemoryDb();
        var project = new Project { Id = Guid.NewGuid(), Name = "P", UserId = "user-A" };
        db.Projects.Add(project);
        await db.SaveChangesAsync();

        var handler = new CreateTaskCommandHandler(db, TestFactory.CreateCurrentUser("user-A").Object);

        var dto = await handler.Handle(
            new CreateTaskCommand(
                Title: "Wire JWT",
                Description: null,
                DueDate: null,
                Priority: Priority.High,
                ProjectId: project.Id),
            CancellationToken.None);

        dto.Title.Should().Be("Wire JWT");
        dto.Priority.Should().Be(Priority.High);
        dto.Status.Should().Be(DomainTaskStatus.Todo);

        db.Tasks.Should().ContainSingle()
            .Which.ProjectId.Should().Be(project.Id);
    }

    [Fact]
    public async Task Handle_ThrowsForbidden_WhenProjectOwnedByAnotherUser()
    {
        await using var db = TestFactory.CreateInMemoryDb();
        var project = new Project { Id = Guid.NewGuid(), Name = "P", UserId = "user-A" };
        db.Projects.Add(project);
        await db.SaveChangesAsync();

        var handler = new CreateTaskCommandHandler(db, TestFactory.CreateCurrentUser("user-B").Object);

        var act = () => handler.Handle(
            new CreateTaskCommand("X", null, null, Priority.Low, project.Id),
            CancellationToken.None);

        await act.Should().ThrowAsync<ForbiddenException>();
        db.Tasks.Should().BeEmpty();
    }
}
