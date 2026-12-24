namespace AGPTUG.Web.Common.Exceptions;

public sealed class ValidationWebException : Exception, IApplicationException
{
    public ValidationWebException(
        string message,
        IReadOnlyDictionary<string, string[]>? validationErrors = null)
        : base(message)
    {
        ValidationErrors = validationErrors;
    }

    public ErrorCode Code => ErrorCode.Validation;

    public IReadOnlyDictionary<string, string[]>? ValidationErrors { get; }
}
