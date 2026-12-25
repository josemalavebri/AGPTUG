using AGPTUG.Data.Repositories.GestionInvestigacion.Implementations;
using AGPTUG.Tests.Integration.Data.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace AGPTUG.Tests.Integration.Data.GestionInvestigacion;

[Collection("SqlServer"), Trait("Category", "Persistence")]
public sealed class CatalogosRepositoryTests(SqlServerFixture database)
{
    [Fact]
    public async Task Tipos_CreaConsultaYActualiza()
    {
        await using var db = database.CrearContexto();
        var repo = db.Repository<TiposTrabajosTitulacionRepository>();
        var nombre = RepositoryScenario.Nombre();
        await repo.CreateAsync(new() { Nombre = nombre });
        var item = Assert.Single(await repo.GetAllAsync(), x => x.Nombre == nombre);
        Assert.NotNull(await repo.GetByIdAsync(item.Id));
        Assert.True(await repo.UpdateAsync(item.Id, new() { Nombre = nombre + " editado" }));
        db.ChangeTracker.Clear();
        Assert.Equal(nombre + " editado", (await repo.GetByIdAsync(item.Id))!.Nombre);
        Assert.False(await repo.UpdateAsync(int.MaxValue, new() { Nombre = nombre }));
        Assert.Null(await repo.GetByIdAsync(int.MaxValue));
    }

    [Fact]
    public async Task LineasYSublineas_CrudYConsultasDeRelacion()
    {
        await using var db = database.CrearContexto();
        var repo = db.Repository<LineasInvestigacionRepository>();
        var nombre = RepositoryScenario.Nombre();
        var linea = await repo.CreateAsync(new() { Nombre = nombre, Descripcion = "Descripción" });
        Assert.NotNull(linea);
        Assert.True(await repo.ExistsAsync(linea.Id));
        Assert.True(await repo.ExistsByNombreAsync(nombre));
        Assert.False(await repo.ExistsByNombreAsync(nombre, linea.Id));
        var sub = await repo.CreateSublineaAsync(new() { Nombre = nombre, LineaInvestigacionId = linea.Id });
        Assert.NotNull(sub);
        Assert.True(await repo.HasSublineasAsync(linea.Id));
        Assert.True(await repo.ExistsSublineaAsync(sub.Id));
        Assert.True(await repo.ExistsSublineaByNombreAsync(linea.Id, nombre));
        Assert.False(await repo.ExistsSublineaByNombreAsync(linea.Id, nombre, sub.Id));
        Assert.False(await repo.HasVersionesAsync(sub.Id));
        Assert.True(await repo.UpdateAsync(linea.Id, new() { Nombre = nombre + " editado" }));
        Assert.True(await repo.UpdateSublineaAsync(sub.Id, new() { Nombre = nombre + " editado", LineaInvestigacionId = linea.Id }));
        Assert.Contains(await repo.GetAllAsync(), x => x.Id == linea.Id);
        Assert.Contains(await repo.GetAllSublineasAsync(default), x => x.Id == sub.Id);
        Assert.Equal(nombre + " editado", (await repo.GetSublineaByIdAsync(sub.Id))!.Nombre);
        Assert.True(await repo.DeleteSublineaAsync(sub.Id));
        Assert.Null(await repo.GetSublineaByIdAsync(sub.Id));
        Assert.True(await repo.DeleteAsync(linea.Id));
        Assert.Null(await repo.GetByIdAsync(linea.Id));
    }
}
