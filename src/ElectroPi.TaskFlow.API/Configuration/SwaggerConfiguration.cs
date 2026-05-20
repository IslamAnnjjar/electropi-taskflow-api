using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace ElectroPi.TaskFlow.API.Configuration;
public static class SwaggerConfiguration
{
    public const string JwtSecuritySchemeId = "Bearer";
    public static IServiceCollection AddTaskFlowSwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "ElectroPi TaskFlow API",
                Version = "v1",
                Description = "ElectroPi Clean Architecture + CQRS project & task management API.",
            });

            var jwtScheme = new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Description = "JWT bearer token. Example: \"Bearer {token}\"",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Reference = new OpenApiReference
                {
                    Id = JwtSecuritySchemeId,
                    Type = ReferenceType.SecurityScheme,
                },
            };

            options.AddSecurityDefinition(JwtSecuritySchemeId, jwtScheme);
            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                [jwtScheme] = Array.Empty<string>(),
            });

            options.OperationFilter<AuthorizeCheckOperationFilter>();
        });

        return services;
    }

    public static WebApplication UseTaskFlowSwagger(this WebApplication app)
    {
        app.UseSwagger();
        return app;
    }

    public static WebApplication UseTaskFlowSwaggerUI(this WebApplication app)
    {
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "ElectroPi TaskFlow API v1");
            options.RoutePrefix = "swagger";
        });

        return app;
    }
}

public sealed class AuthorizeCheckOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var hasAuthorize =
            context.MethodInfo.DeclaringType?.GetCustomAttributes(true)
                .OfType<Microsoft.AspNetCore.Authorization.AuthorizeAttribute>().Any() == true
            || context.MethodInfo.GetCustomAttributes(true)
                .OfType<Microsoft.AspNetCore.Authorization.AuthorizeAttribute>().Any();

        var hasAnonymous = context.MethodInfo.GetCustomAttributes(true)
            .OfType<Microsoft.AspNetCore.Authorization.AllowAnonymousAttribute>().Any();

        if (!hasAuthorize || hasAnonymous)
        {
            operation.Security.Clear();
            return;
        }
    }
}
