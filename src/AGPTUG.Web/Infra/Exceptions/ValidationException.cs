using AGPTUG.Shared.Enums;
using AGPTUG.Shared.Exceptions;

namespace AGPTUG.Web.Exceptions;

public sealed class ValidationException : Exception, IApplicationException
{
    public ErrorCode Code => ErrorCode.Validation;

    public ValidationException(string message)
        : base(message)
    {
    }
}