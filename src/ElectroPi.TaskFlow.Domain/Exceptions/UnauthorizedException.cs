namespace ElectroPi.TaskFlow.Domain.Exceptions;

public sealed class UnauthorizedException : DomainException
{
    private const string DefaultMessage = "Authentication failed.";

    public UnauthorizedException() : base(DefaultMessage)
    {
    }

    public UnauthorizedException(string message) : base(message)
    {
    }
}
