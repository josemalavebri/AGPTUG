using AGPTUG.Data.Repositories.GestionInvestigacion.Implementations;
using AGPTUG.Data.Repositories.GestionUsuarios.Implementations;
using AGPTUG.Tests.Integration.Data.Infrastructure;

namespace AGPTUG.Tests.Integration.Data.GestionInvestigacion;

[Collection("SqlServer"), Trait("Category", "Persistence")]
public sealed class CatalogosRepositoryTests(SqlServerFixture database)
{
    [Fact]
    public async Task PerfilDocente_ConsultaTiposDeTrabajoExistentes()
    {
        await using var db = database.CrearContexto();
        var tipos = await db.Repository<PerfilDocenteRepository>().GetTiposTrabajoTitulacionAsync();
        Assert.Contains(tipos, tipo => tipo.Nombre == "Desarrollo");
        Assert.Contains(tipos, tipo => tipo.Nombre == "Investigación");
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
