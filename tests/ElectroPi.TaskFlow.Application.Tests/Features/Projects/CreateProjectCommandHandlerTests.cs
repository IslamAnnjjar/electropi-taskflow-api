using ElectroPi.TaskFlow.Application.Features.Projects.CreateProject;
using ElectroPi.TaskFlow.Application.Tests.TestSupport;
using FluentAssertions;
using Xunit;

namespace ElectroPi.TaskFlow.Application.Tests.Features.Projects;

public class CreateProjectCommandHandlerTests
{
    [Fact]
    public async Task Handle_PersistsProjectOwnedByCurrentUser()
    {
        await using var db = TestFactory.CreateInMemoryDb();
        var currentUser = TestFactory.CreateCurrentUser("user-123").Object;
        var handler = new CreateProjectCommandHandler(db, currentUser);

        var dto = await handler.Handle(
            new CreateProjectCommand("Website Revamp", "Q4 initiative"),
            CancellationToken.None);

        dto.Name.Should().Be("Website Revamp");
        dto.Description.Should().Be("Q4 initiative");
        dto.TaskCount.Should().Be(0);

        var stored = db.Projects.Single();
        stored.UserId.Should().Be("user-123");
        stored.Id.Should().Be(dto.Id);
    }
}
