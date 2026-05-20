using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using ElectroPi.TaskFlow.Infrastructure.Identity;

namespace ElectroPi.TaskFlow.Infrastructure.Persistence;
public static class ApplicationDbContextSeeder
{
    public static async Task SeedRolesAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        foreach (var role in Roles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }
}
