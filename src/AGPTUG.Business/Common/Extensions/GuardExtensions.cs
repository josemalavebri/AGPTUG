namespace AGPTUG.Business.Common.Extensions;

public static class GuardExtensions
{
    public static T EnsureFound<T>(this T? entity, string message) where T : class
    {
        return entity ?? throw new BusinessException(ErrorCode.NotFound, message);
    }

    public static void Ensure(this bool condition, ErrorCode code, string message)
    {
        if (!condition)
            throw new BusinessException(code, message);
    }
}
