using ElectroPi.TaskFlow.Application.Features.Projects.GetAllProjects;
using ElectroPi.TaskFlow.Application.Tests.TestSupport;
using ElectroPi.TaskFlow.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace ElectroPi.TaskFlow.Application.Tests.Features.Projects;

public class GetAllProjectsQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsPaginatedProjects_ForCurrentUserOnly()
    {
        await using var db = TestFactory.CreateInMemoryDb();
        var userA = "user-A";
        var userB = "user-B";

        for (var i = 0; i < 12; i++)
        {
            db.Projects.Add(new Project
            {
                Id = Guid.NewGuid(),
                Name = $"A-{i}",
                UserId = userA,
                CreatedAt = DateTime.UtcNow.AddMinutes(-i),
            });
        }

        db.Projects.Add(new Project { Id = Guid.NewGuid(), Name = "B-1", UserId = userB });
        await db.SaveChangesAsync();

        var handler = new GetAllProjectsQueryHandler(db, TestFactory.CreateCurrentUser(userA).Object);

        var page1 = await handler.Handle(new GetAllProjectsQuery(Page: 1, PageSize: 5), CancellationToken.None);
        var page2 = await handler.Handle(new GetAllProjectsQuery(Page: 2, PageSize: 5), CancellationToken.None);
        var page3 = await handler.Handle(new GetAllProjectsQuery(Page: 3, PageSize: 5), CancellationToken.None);

        page1.Success.Should().BeTrue();
        page1.Page.Should().Be(1);
        page1.PageSize.Should().Be(5);
        page1.TotalCount.Should().Be(12);
        page1.TotalPages.Should().Be(3);
        page1.HasNext.Should().BeTrue();
        page1.HasPrevious.Should().BeFalse();
        page1.Data.Should().HaveCount(5);

        page2.Data.Should().HaveCount(5);
        page2.HasPrevious.Should().BeTrue();
        page2.HasNext.Should().BeTrue();

        page3.Data.Should().HaveCount(2);
        page3.HasNext.Should().BeFalse();
        page3.HasPrevious.Should().BeTrue();
    }
}
