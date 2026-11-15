using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace AGPTUG.Data.Persistence.Extension;

public static class ModelBuilderExtensions
{
    public static void ApplyGlobalQueryFilters(this ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var activoProperty = entityType.FindProperty("Activo");

            if (activoProperty is null ||
                activoProperty.ClrType != typeof(bool))
            {
                continue;
            }

            var parameter = Expression.Parameter(entityType.ClrType, "e");

            var property = Expression.Property(
                parameter,
                activoProperty.PropertyInfo!);

            var filter = Expression.Lambda(
                Expression.Equal(
                    property,
                    Expression.Constant(true)),
                parameter);

            entityType.SetQueryFilter(filter);
        }
    }
}