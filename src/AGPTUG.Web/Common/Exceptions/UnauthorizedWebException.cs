namespace AGPTUG.Web.Common.Exceptions;

public sealed class UnauthorizedWebException(string message)
    : Exception(message), IApplicationException
{
    public ErrorCode Code => ErrorCode.Unauthorized;
}
