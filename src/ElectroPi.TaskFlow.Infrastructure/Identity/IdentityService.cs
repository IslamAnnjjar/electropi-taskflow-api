using Microsoft.AspNetCore.Identity;
using ElectroPi.TaskFlow.Application.Common.Interfaces;
using ElectroPi.TaskFlow.Domain.Entities;
using ElectroPi.TaskFlow.Domain.Exceptions;

namespace ElectroPi.TaskFlow.Infrastructure.Identity;
public sealed class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    public IdentityService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }
    public async Task<ApplicationUser> RegisterAsync(string email, string password)
    {
        var existing = await _userManager.FindByEmailAsync(email);
        if (existing is not null)
        {
            throw new ValidationException(
                new Dictionary<string, string[]>
                {
                    ["Email"] = new[] { "An account with this email already exists." },
                });
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            CreatedAt = DateTime.UtcNow,
        };

        var result = await _userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            var errors = result.Errors
                .GroupBy(e => string.IsNullOrEmpty(e.Code) ? "Registration" : e.Code)
                .ToDictionary(g => g.Key, g => g.Select(e => e.Description).ToArray());

            throw new ValidationException(errors);
        }

        await _userManager.AddToRoleAsync(user, Roles.User);
        return user;
    }
    public async Task<ApplicationUser?> ValidateCredentialsAsync(string email, string password)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
        {
            return null;
        }

        var valid = await _userManager.CheckPasswordAsync(user, password);
        return valid ? user : null;
    }
}
