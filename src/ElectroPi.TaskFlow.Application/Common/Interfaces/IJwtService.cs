using ElectroPi.TaskFlow.Domain.Entities;

namespace ElectroPi.TaskFlow.Application.Common.Interfaces;
public interface IJwtService
{
    string GenerateToken(ApplicationUser user, IEnumerable<string> roles);
    Task<string> GenerateTokenAsync(ApplicationUser user, CancellationToken cancellationToken = default);
    DateTime GetTokenExpiration();
}
