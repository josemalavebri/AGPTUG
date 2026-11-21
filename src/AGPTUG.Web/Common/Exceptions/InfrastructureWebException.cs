namespace AGPTUG.Web.Common.Exceptions;

public sealed class InfrastructureWebException(string message)
    : Exception(message), IApplicationException
{
    public ErrorCode Code => ErrorCode.Infrastructure;
}
