using AGPTUG.Data.PropuestasHistoricas.Entities;
using AGPTUG.Data.PropuestasHistoricas.Implementations;
using AGPTUG.Models.Common.Query;
using AGPTUG.Tests.Integration.Data.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace AGPTUG.Tests.Integration.Data.Herramientas;

[Collection("SqlServer"), Trait("Category", "Persistence")]
public sealed class PropuestasHistoricasRepositoryTests(SqlServerFixture database)
{
    [Fact]
    public async Task Consulta_PaginaOrdenaYCuentaResultadosSinSeguimiento()
    {
        await using var db = database.CrearContextoHistorico();
        var term = RepositoryScenario.Nombre();
        db.PropuestasHistoricas.AddRange(Enumerable.Range(1, 3).Select(i => new PropuestaHistorica { Titulo = term + i, Autores = "Autor de prueba" }));
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        var repo = new PropuestasHistoricasRepository(db);
        var first = await repo.GetAllAsync(1, 2, term);
        var second = await repo.GetAllAsync(2, 2, term);
        var oldestFirst = await repo.GetAllAsync(1, 3, term, EOrderDirection.Asc);
        Assert.Equal(3, first.TotalRecords);
        Assert.Equal(2, first.TotalPages);
        Assert.Equal(2, first.Items.Count());
        Assert.Single(second.Items);
        Assert.Empty(first.Items.Select(x => x.Id).Intersect(second.Items.Select(x => x.Id)));
        Assert.Equal(first.Items.Concat(second.Items).Select(x => x.Id).Reverse(),
            oldestFirst.Items.Select(x => x.Id));
        var id = first.Items.First().Id;
        Assert.Equal(term + "1", (await repo.GetByIdAsync(id))!.Titulo);
        Assert.Null(await repo.GetByIdAsync(int.MaxValue));
        Assert.Empty(db.ChangeTracker.Entries());
        Assert.Empty(await db.Database.GetPendingMigrationsAsync());
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData(" ", " ")]
    public async Task Consulta_CamposVacios_MuestraTextosAlternativos(string? carrera, string? titulo)
    {
        await using var db = database.CrearContextoHistorico();
        var term = RepositoryScenario.Nombre();
        var propuesta = new PropuestaHistorica
        {
            Carrera = carrera,
            Titulo = titulo,
            Numero = term
        };
        db.PropuestasHistoricas.Add(propuesta);
        await db.SaveChangesAsync();

        var repo = new PropuestasHistoricasRepository(db);
        var item = Assert.Single((await repo.GetAllAsync(1, 10, term)).Items);
        Assert.Equal("Sin Carrera", item.Carrera);
        Assert.Equal("Sin titulo", item.Titulo);
        var detalle = await repo.GetByIdAsync(propuesta.Id);
        Assert.Equal("Sin Carrera", detalle!.Carrera);
        Assert.Equal("Sin titulo", detalle.Titulo);
    }

    [Theory]
    [InlineData("Titulo")]
    [InlineData("Autores")]
    [InlineData("Tutor")]
    [InlineData("Carrera")]
    [InlineData("Estudiantes")]
    [InlineData("Numero")]
    public async Task Consulta_BuscaEnCadaCampoEIgnoraNulos(string field)
    {
        await using var db = database.CrearContextoHistorico();
        var term = RepositoryScenario.Nombre();
        var entity = new PropuestaHistorica();
        typeof(PropuestaHistorica).GetProperty(field)!.SetValue(entity, term);
        db.Add(entity);
        await db.SaveChangesAsync();
        var result = await new PropuestasHistoricasRepository(db).GetAllAsync(1, 10, " " + term + " ");
        Assert.Equal(entity.Id, Assert.Single(result.Items).Id);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 0)]
    public async Task Consulta_PaginacionInvalida_SeRechaza(int page, int size)
    {
        await using var db = database.CrearContextoHistorico();
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => new PropuestasHistoricasRepository(db).GetAllAsync(page, size, null));
    }
}
