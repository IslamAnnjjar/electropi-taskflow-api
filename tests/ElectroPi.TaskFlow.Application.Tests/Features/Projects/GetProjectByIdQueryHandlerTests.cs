using ElectroPi.TaskFlow.Application.Features.Projects.GetProjectById;
using ElectroPi.TaskFlow.Application.Tests.TestSupport;
using ElectroPi.TaskFlow.Domain.Entities;
using ElectroPi.TaskFlow.Domain.Exceptions;
using FluentAssertions;
using Xunit;

namespace ElectroPi.TaskFlow.Application.Tests.Features.Projects;

public class GetProjectByIdQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsProject_WhenOwnedByCurrentUser()
    {
        await using var db = TestFactory.CreateInMemoryDb();
        var project = new Project
        {
            Id = Guid.NewGuid(),
            Name = "Owned",
            UserId = "user-A",
        };
        db.Projects.Add(project);
        await db.SaveChangesAsync();

        var handler = new GetProjectByIdQueryHandler(db, TestFactory.CreateCurrentUser("user-A").Object);

        var dto = await handler.Handle(new GetProjectByIdQuery(project.Id), CancellationToken.None);

        dto.Id.Should().Be(project.Id);
        dto.Name.Should().Be("Owned");
    }

    [Fact]
    public async Task Handle_ThrowsForbidden_WhenProjectOwnedByAnotherUser()
    {
        await using var db = TestFactory.CreateInMemoryDb();
        var project = new Project { Id = Guid.NewGuid(), Name = "Owned by A", UserId = "user-A" };
        db.Projects.Add(project);
        await db.SaveChangesAsync();

        var handler = new GetProjectByIdQueryHandler(db, TestFactory.CreateCurrentUser("user-B").Object);

        var act = () => handler.Handle(new GetProjectByIdQuery(project.Id), CancellationToken.None);

        await act.Should().ThrowAsync<ForbiddenException>();
    }

    [Fact]
    public async Task Handle_ThrowsNotFound_WhenProjectDoesNotExist()
    {
        await using var db = TestFactory.CreateInMemoryDb();
        var handler = new GetProjectByIdQueryHandler(db, TestFactory.CreateCurrentUser("user-A").Object);

        var act = () => handler.Handle(new GetProjectByIdQuery(Guid.NewGuid()), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
