using ElectroPi.TaskFlow.API.Configuration;
using ElectroPi.TaskFlow.API.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddTaskFlowControllers()
    .AddTaskFlowLayers(builder.Configuration)
    .AddTaskFlowAuthentication(builder.Configuration, builder.Environment)
    .AddTaskFlowApiVersioning()
    .AddTaskFlowSwagger()
    .AddTaskFlowCors(builder.Configuration, builder.Environment)
    .AddTaskFlowRateLimiting(builder.Configuration);

var app = builder.Build();

app.UseTaskFlowPipeline();
await app.MigrateAndSeedDatabaseAsync(builder.Configuration);

app.Run();

public partial class Program;
