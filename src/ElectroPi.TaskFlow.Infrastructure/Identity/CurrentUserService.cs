using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using ElectroPi.TaskFlow.Application.Common.Interfaces;

namespace ElectroPi.TaskFlow.Infrastructure.Identity;
public sealed class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? Principal => _httpContextAccessor.HttpContext?.User;
    public string? UserId =>
        Principal?.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? Principal?.FindFirstValue("sub");
    public string? Email =>
        Principal?.FindFirstValue(ClaimTypes.Email)
        ?? Principal?.FindFirstValue("email");
    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated ?? false;
}
