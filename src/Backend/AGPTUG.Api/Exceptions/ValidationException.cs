using SGTS.Shared.Enums;
using SGTS.Shared.Exceptions;

namespace SGTS.Web.Exceptions;

public sealed class ValidationException : Exception, IApplicationException
{
    public ErrorCode Code => ErrorCode.Validation;

    public ValidationException(string message)
        : base(message)
    {
    }
}