using AGPTUG.Shared.Enums;
using AGPTUG.Shared.Exceptions;

namespace AGPTUG.Web.Infra.Exceptions;

public sealed class ValidationException(string message) : Exception(message), IApplicationException
{
    public ErrorCode Code => ErrorCode.Validation;
}