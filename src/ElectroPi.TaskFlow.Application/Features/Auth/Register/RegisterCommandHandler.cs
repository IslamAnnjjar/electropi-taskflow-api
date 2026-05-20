using MediatR;
using ElectroPi.TaskFlow.Application.Common.Interfaces;
using ElectroPi.TaskFlow.Application.DTOs;

namespace ElectroPi.TaskFlow.Application.Features.Auth.Register;
public sealed class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponse>
{
    private readonly IIdentityService _identity;
    private readonly IJwtService _jwt;
    public RegisterCommandHandler(IIdentityService identity, IJwtService jwt)
    {
        _identity = identity;
        _jwt = jwt;
    }
    public async Task<AuthResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var user = await _identity.RegisterAsync(request.Email, request.Password);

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
