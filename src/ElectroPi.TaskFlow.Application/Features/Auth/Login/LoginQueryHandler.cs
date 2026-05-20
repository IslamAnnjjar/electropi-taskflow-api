using MediatR;
using ElectroPi.TaskFlow.Application.Common.Interfaces;
using ElectroPi.TaskFlow.Application.DTOs;
using ElectroPi.TaskFlow.Domain.Exceptions;

namespace ElectroPi.TaskFlow.Application.Features.Auth.Login;
public sealed class LoginQueryHandler : IRequestHandler<LoginQuery, AuthResponse>
{
    private const string InvalidCredentialsMessage = "Invalid email or password.";

    private readonly IIdentityService _identity;
    private readonly IJwtService _jwt;
    public LoginQueryHandler(IIdentityService identity, IJwtService jwt)
    {
        _identity = identity;
        _jwt = jwt;
    }
    public async Task<AuthResponse> Handle(LoginQuery request, CancellationToken cancellationToken)
    {
        var user = await _identity.ValidateCredentialsAsync(request.Email, request.Password)
            ?? throw new UnauthorizedException(InvalidCredentialsMessage);

        var token = await _jwt.GenerateTokenAsync(user, cancellationToken);
        var expiresAt = _jwt.GetTokenExpiration();

        return new AuthResponse
        {
            Token = token,
            ExpiresAt = expiresAt,
            UserId = user.Id,
            Email = user.Email ?? request.Email,
        };
    }
}
