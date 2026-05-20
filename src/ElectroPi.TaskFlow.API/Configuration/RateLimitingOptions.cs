namespace ElectroPi.TaskFlow.API.Configuration;

public sealed class RateLimitingOptions
{
    public const string SectionName = "RateLimiting";

    public RateLimitWindowOptions Global { get; init; } = new()
    {
        PermitLimit = 100,
        WindowSeconds = 60,
    };

    public RateLimitWindowOptions Auth { get; init; } = new()
    {
        PermitLimit = 5,
        WindowSeconds = 60,
    };
}

public sealed class RateLimitWindowOptions
{
    public int PermitLimit { get; init; } = 100;
    public int WindowSeconds { get; init; } = 60;
}
