using ElectroPi.TaskFlow.Domain.Entities;

namespace ElectroPi.TaskFlow.Application.Common.Interfaces;
public interface IIdentityService
{
    Task<ApplicationUser> RegisterAsync(string email, string password);
    Task<ApplicationUser?> ValidateCredentialsAsync(string email, string password);
}
