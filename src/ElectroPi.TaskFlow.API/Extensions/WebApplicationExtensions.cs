using Microsoft.EntityFrameworkCore;
using ElectroPi.TaskFlow.API.Middleware;
using ElectroPi.TaskFlow.API.Configuration;
using ElectroPi.TaskFlow.Infrastructure.Persistence;

namespace ElectroPi.TaskFlow.API.Extensions;

internal static class WebApplicationExtensions
{
    public static WebApplication UseTaskFlowPipeline(this WebApplication app)
    {
        app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
        app.UseTaskFlowSwagger();
        app.UseTaskFlowSwaggerUI();

        if (!app.Environment.IsDevelopment())
        {
            app.UseHttpsRedirection();
        }

        app.UseCors(ApiConstants.CorsPolicyName);
        app.UseAuthentication();
        app.UseRateLimiter();
        app.UseAuthorization();
        app.MapControllers();

        return app;
    }

    public static async Task MigrateAndSeedDatabaseAsync(
        this WebApplication app,
        IConfiguration configuration)
    {
        var autoMigrate = configuration.GetValue("Database:AutoMigrate", defaultValue: true);
        if (!autoMigrate)
        {
            return;
        }

        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();
        await ApplicationDbContextSeeder.SeedRolesAsync(scope.ServiceProvider);

        var seedDemoData = configuration.GetValue("Database:SeedDemoData", defaultValue: true);
        if (seedDemoData)
        {
            await ApplicationDbContextDataSeeder.SeedDemoDataAsync(scope.ServiceProvider);
        }
    }
}
