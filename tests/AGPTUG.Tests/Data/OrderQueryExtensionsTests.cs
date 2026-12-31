using AGPTUG.Data.Persistence.Extensions;
using AGPTUG.Models.Common.Query;

namespace AGPTUG.Tests.Unit.Data;

public sealed class OrderQueryExtensionsTests
{
    [Fact]
    public void OrderByDirection_DesempataFechasIgualesPorIdEnAmbosSentidos()
    {
        var fecha = new DateTime(2026, 1, 1);
        var items = new[]
        {
            new Item(2, fecha),
            new Item(3, fecha.AddDays(1)),
            new Item(1, fecha)
        }.AsQueryable();

        Assert.Equal(new[] { 1, 2, 3 }, items
            .OrderByDirection(EOrderDirection.Asc, item => item.Fecha, item => item.Id)
            .Select(item => item.Id));
        Assert.Equal(new[] { 3, 2, 1 }, items
            .OrderByDirection(EOrderDirection.Desc, item => item.Fecha, item => item.Id)
            .Select(item => item.Id));
    }

    [Fact]
    public void OrderByDirection_OrdenaPorIdSinDesempateDuplicado()
    {
        var items = new[] { new Item(2, DateTime.MinValue), new Item(1, DateTime.MinValue) }.AsQueryable();

        Assert.Equal(new[] { 1, 2 }, items
            .OrderByDirection(EOrderDirection.Asc, item => item.Id)
            .Select(item => item.Id));
        Assert.Equal(new[] { 2, 1 }, items
            .OrderByDirection(EOrderDirection.Desc, item => item.Id)
            .Select(item => item.Id));
    }

    private sealed record Item(int Id, DateTime Fecha);
}
