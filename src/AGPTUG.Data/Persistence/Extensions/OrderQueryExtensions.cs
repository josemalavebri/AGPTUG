namespace AGPTUG.Data.Persistence.Extensions;

public static class OrderQueryExtensions
{
    public static IOrderedQueryable<T> OrderByDirection<T, TKey>(
        this IQueryable<T> query,
        EOrderDirection direction,
        Expression<Func<T, TKey>> key)
    {
        return direction == EOrderDirection.Asc
            ? query.OrderBy(key)
            : query.OrderByDescending(key);
    }

    public static IOrderedQueryable<T> OrderByDirection<T, TKey>(
        this IQueryable<T> query,
        EOrderDirection direction,
        Expression<Func<T, TKey>> key,
        Expression<Func<T, int>> id)
    {
        return direction == EOrderDirection.Asc
            ? query.OrderBy(key).ThenBy(id)
            : query.OrderByDescending(key).ThenByDescending(id);
    }
}
