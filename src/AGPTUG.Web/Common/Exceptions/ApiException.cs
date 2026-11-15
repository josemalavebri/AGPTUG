using AGPTUG.Shared.Enums;
using AGPTUG.Shared.Exceptions;

namespace AGPTUG.Web.Infra.Exceptions;

public sealed class WebException(
    ErrorCode code,
    string message) : Exception(message), IApplicationException
{
    public ErrorCode Code { get; } = code;
}