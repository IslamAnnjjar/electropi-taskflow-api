using ElectroPi.TaskFlow.Application.Common.Interfaces;
using ElectroPi.TaskFlow.Application.Features.Auth.Login;
using ElectroPi.TaskFlow.Domain.Entities;
using ElectroPi.TaskFlow.Domain.Exceptions;
using FluentAssertions;
using Moq;
using Xunit;

namespace ElectroPi.TaskFlow.Application.Tests.Features.Auth;

public class LoginQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsAuthResponse_WhenCredentialsValid()
    {
        var user = new ApplicationUser { Id = "user-1", Email = "a@b.com", UserName = "a@b.com" };
        var identity = new Mock<IIdentityService>();
        identity
            .Setup(x => x.ValidateCredentialsAsync("a@b.com", "pwd"))
            .ReturnsAsync(user);

        var expires = DateTime.UtcNow.AddHours(24);
        var jwt = new Mock<IJwtService>();
        jwt.Setup(x => x.GenerateTokenAsync(user, It.IsAny<CancellationToken>())).ReturnsAsync("signed-jwt");
        jwt.Setup(x => x.GetTokenExpiration()).Returns(expires);

        var handler = new LoginQueryHandler(identity.Object, jwt.Object);

        var response = await handler.Handle(new LoginQuery("a@b.com", "pwd"), CancellationToken.None);

        response.Token.Should().Be("signed-jwt");
        response.UserId.Should().Be("user-1");
        response.Email.Should().Be("a@b.com");
        response.ExpiresAt.Should().Be(expires);
    }

    [Fact]
    public async Task Handle_ThrowsUnauthorized_WhenCredentialsInvalid()
    {
        var identity = new Mock<IIdentityService>();
        identity
            .Setup(x => x.ValidateCredentialsAsync(It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync((ApplicationUser?)null);

        var handler = new LoginQueryHandler(identity.Object, Mock.Of<IJwtService>());

        var act = () => handler.Handle(new LoginQuery("a@b.com", "bad"), CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedException>();
    }
}
