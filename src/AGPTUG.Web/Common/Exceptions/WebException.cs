namespace AGPTUG.Web.Common.Exceptions;

public sealed class WebException(
    ErrorCode code,
    string message) : Exception(message), IApplicationException
{
    public ErrorCode Code { get; } = code;
}