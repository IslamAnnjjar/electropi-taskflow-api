using ElectroPi.TaskFlow.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace ElectroPi.TaskFlow.Application.Tests.TestSupport;

internal static class TestFactory
{
    public static TestDbContext CreateInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        return new TestDbContext(options);
    }

    public static Mock<ICurrentUserService> CreateCurrentUser(string userId, string email = "user@test.local")
    {
        var mock = new Mock<ICurrentUserService>();
        mock.SetupGet(x => x.UserId).Returns(userId);
        mock.SetupGet(x => x.Email).Returns(email);
        mock.SetupGet(x => x.IsAuthenticated).Returns(true);
        return mock;
    }
}
