using System.Net;
using System.Text.Json;
using ElectroPi.TaskFlow.Application.Common.Wrappers;
using ElectroPi.TaskFlow.Domain.Exceptions;
using DomainValidationException = ElectroPi.TaskFlow.Domain.Exceptions.ValidationException;

namespace ElectroPi.TaskFlow.API.Middleware;
public sealed class GlobalExceptionHandlerMiddleware
{
    private const string GenericFailureMessage = "An unexpected error occurred.";

    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;
    private readonly IHostEnvironment _env;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    public GlobalExceptionHandlerMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionHandlerMiddleware> logger,
        IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleAsync(context, ex);
        }
    }

    private async Task HandleAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message, errors) = exception switch
        {
            NotFoundException nf => ((int)HttpStatusCode.NotFound, nf.Message, (IEnumerable<string>?)null),
            ForbiddenException fb => ((int)HttpStatusCode.Forbidden, fb.Message, null),
            UnauthorizedException ux => ((int)HttpStatusCode.Unauthorized, ux.Message, null),
            DomainValidationException ve => (
                (int)HttpStatusCode.BadRequest,
                ve.Message,
                ve.Errors.SelectMany(kvp => kvp.Value).ToArray() as IEnumerable<string>),
            UnauthorizedAccessException ua => ((int)HttpStatusCode.Unauthorized, ua.Message, null),
            _ => ((int)HttpStatusCode.InternalServerError,
                _env.IsDevelopment() ? exception.Message : GenericFailureMessage,
                null),
        };

        if (statusCode >= 500)
        {
            _logger.LogError(exception, "Unhandled exception while processing {Path}", context.Request.Path);
        }
        else
        {
            _logger.LogWarning(exception, "Handled exception while processing {Path}: {Message}",
                context.Request.Path, exception.Message);
        }

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var payload = ApiResponse<object>.Fail(message, errors);
        await context.Response.WriteAsync(JsonSerializer.Serialize(payload, JsonOptions));
    }
}
