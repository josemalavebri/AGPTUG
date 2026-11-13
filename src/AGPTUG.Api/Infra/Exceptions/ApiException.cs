using AGPTUG.Shared.Enums;
using AGPTUG.Shared.Exceptions;

namespace AGPTUG.Api.Infra.Exceptions;

public sealed class ApiException : Exception, IApplicationException
{
    public ErrorCode Code { get; }

    public ApiException(
        ErrorCode code,
        string message)
        : base(message)
    {
        Code = code;
    }
}