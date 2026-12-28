namespace AGPTUG.Business.Common.Extensions;

public static class BusinessValidationExtensions
{
    public static T RequireFound<T>([NotNull] this T? entity, string message) where T : class
    {
        return entity ?? throw new BusinessException(ErrorCode.NotFound, message);
    }

    public static void RequireCondition(
        [DoesNotReturnIf(false)] this bool condition,
        ErrorCode code,
        string message)
    {
        if (!condition)
            throw new BusinessException(code, message);
    }
}
