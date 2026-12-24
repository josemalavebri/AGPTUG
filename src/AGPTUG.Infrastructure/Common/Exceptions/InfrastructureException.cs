namespace AGPTUG.Infrastructure.Common.Exceptions;

public class InfrastructureException : Exception, IApplicationException
{
    public ErrorCode Code { get; }

    public InfrastructureException(ErrorCode code, string message)
        : base(message)
    {
        Code = code;
    }

    public InfrastructureException(
        ErrorCode code,
        string message,
        Exception innerException)
        : base(message, innerException)
    {
        Code = code;
    }
}