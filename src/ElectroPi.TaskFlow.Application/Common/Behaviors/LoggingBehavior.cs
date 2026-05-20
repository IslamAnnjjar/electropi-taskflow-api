using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ElectroPi.TaskFlow.Application.Common.Behaviors;
public sealed class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;
    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var correlationId = Guid.NewGuid().ToString("N");
        var stopwatch = Stopwatch.StartNew();

        _logger.LogInformation(
            "[BEGIN] {RequestName} ({CorrelationId})",
            requestName,
            correlationId);

        try
        {
            var response = await next();
            stopwatch.Stop();

            _logger.LogInformation(
                "[END] {RequestName} ({CorrelationId}) completed in {ElapsedMs} ms",
                requestName,
                correlationId,
                stopwatch.ElapsedMilliseconds);

            return response;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(
                ex,
                "[FAIL] {RequestName} ({CorrelationId}) failed after {ElapsedMs} ms",
                requestName,
                correlationId,
                stopwatch.ElapsedMilliseconds);
            throw;
        }
    }
}
