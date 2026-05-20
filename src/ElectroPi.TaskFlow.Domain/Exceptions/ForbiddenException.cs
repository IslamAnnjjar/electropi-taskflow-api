namespace ElectroPi.TaskFlow.Domain.Exceptions;
public sealed class ForbiddenException : DomainException
{
    private const string DefaultMessage = "You are not authorized to access this resource.";
    public ForbiddenException() : base(DefaultMessage)
    {
    }
    public ForbiddenException(string message) : base(message)
    {
    }
}
