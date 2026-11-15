
namespace AGPTUG.Data.Common.Exceptions;

public class PersistenceException
    : Exception, IApplicationException
{
    public ErrorCode Code { get; }

    public PersistenceException(
        ErrorCode code,
        string message)
        : base(message)
    {
        Code = code;
    }

    public PersistenceException(
        ErrorCode code,
        string message,
        Exception innerException)
        : base(message, innerException)
    {
        Code = code;
    }
}