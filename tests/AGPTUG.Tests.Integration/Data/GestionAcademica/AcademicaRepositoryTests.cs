using AGPTUG.Data.Repositories.GestionAcademica.Implementations;
using AGPTUG.Tests.Integration.Data.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace AGPTUG.Tests.Integration.Data.GestionAcademica;

[Collection("SqlServer"), Trait("Category", "Persistence")]
public sealed class AcademicaRepositoryTests(SqlServerFixture database)
{
    [Fact]
    public async Task Ciclos_CrudYCatalogoEstados()
    {
        await using var db = database.CrearContexto();
        var repo = db.Repository<CiclosAcademicosRepository>();
        var nombre = RepositoryScenario.Nombre();
        await repo.CreateAsync(new() { Nombre = nombre, FechaInicio = new(2026, 1, 1), FechaFin = new(2026, 12, 31), EstadoCicloId = 3 });
        var ciclo = await db.CiclosAcademicos.SingleAsync(x => x.Nombre == nombre);
        Assert.True(await repo.ExistsAsync(ciclo.Id));
        Assert.NotNull(await repo.GetByIdAsync(ciclo.Id));
        Assert.Contains(await repo.GetAllAsync(new()), x => x.Id == ciclo.Id);
        Assert.NotEmpty(await repo.GetEstadosAsync());
        Assert.True(await repo.UpdateAsync(ciclo.Id, new() { Nombre = nombre + " editado", FechaInicio = ciclo.FechaInicio, FechaFin = ciclo.FechaFin, EstadoCicloId = 2 }));
        Assert.Equal(nombre + " editado", (await repo.GetByIdAsync(ciclo.Id))!.Nombre);
        Assert.True(await repo.DeleteAsync(ciclo.Id));
        Assert.False(await repo.ExistsAsync(ciclo.Id));
        Assert.False(await repo.DeleteAsync(ciclo.Id));
    }

    [Fact]
    public async Task Estudiantes_CreaActualizaYEncuentraPorCedula()
    {
        await using var db = database.CrearContexto();
        var data = await db.PropuestaAsync();
        var repo = db.Repository<EstudiantesRepository>();
        var original = await db.Estudiantes.SingleAsync(x => x.Id == data.Estudiante);
        Assert.True(await repo.HasParticipationInCycleAsync(original.Id, data.Ciclo));
        Assert.False(await repo.HasParticipationInCycleAsync(original.Id, int.MaxValue));
        var cedula = RepositoryScenario.Cedula();
        var created = await repo.CreateAsync(new() { Cedula = cedula, Nombres = "Ana", Apellidos = "Pérez", Correo = cedula + "@example.test", Telefono = "0912345678", CarreraId = original.CarreraId });
        Assert.NotNull(created);
        Assert.True(await repo.ExistsAsync(created.Id));
        Assert.True(await repo.ExistsByCedulaAsync(cedula));
        Assert.Equal(created.Id, (await repo.GetByCedulaAsync(cedula))!.Id);
        Assert.NotNull(await repo.UpdateAsync(created.Id, new() { Cedula = cedula, Nombres = "María", Apellidos = "Pérez", Correo = cedula + "@example.test", Telefono = "0912345678", CarreraId = original.CarreraId }));
        Assert.Equal("María", (await repo.GetByIdAsync(created.Id))!.Nombres);
        Assert.Contains(await repo.GetAllAsync(new()), x => x.Id == created.Id);
        Assert.Null(await repo.GetByIdAsync(int.MaxValue));
    }

    [Fact]
    public async Task Propuestas_CreaParticipacionesYVersionActualYDesactiva()
    {
        await using var db = database.CrearContexto();
        var data = await db.PropuestaAsync();
        var repo = db.Repository<PropuestasRepository>();
        Assert.True(await repo.ExistsAsync(data.Propuesta));
        Assert.NotNull(await repo.GetByIdAsync(data.Propuesta));
        Assert.Contains(await repo.GetAllAsync(new()), x => x.Id == data.Propuesta);
        Assert.True(await db.ParticipacionesPropuestas.AnyAsync(x => x.EstudianteId == data.Estudiante && x.CicloAcademicoId == data.Ciclo));
        Assert.True(await repo.DeleteAsync(data.Propuesta));
        Assert.False(await repo.ExistsAsync(data.Propuesta));
        Assert.Null(await repo.GetByIdAsync(data.Propuesta));
    }

    [Fact]
    public async Task Versiones_CreaSegundaYConservaUnaSolaActual()
    {
        await using var db = database.CrearContexto();
        var data = await db.PropuestaAsync();
        var repo = db.Repository<VersionesPropuestasRepository>();
        var nueva = await repo.CreateAsync(data.Propuesta, new() { SublineaInvestigacionId = 1, Titulo = "Segunda", ObjetivoGeneral = "Objetivo", ObjetivosEspecificos = "Específicos", Alcance = "Alcance" });
        Assert.NotNull(nueva);
        Assert.True(await repo.ExistsAsync(nueva.Id));
        Assert.True(await repo.HasCurrentVersionAsync(data.Propuesta));
        Assert.Equal(2, (await repo.GetAllByPropuestaAsync(data.Propuesta)).Count);
        Assert.Equal(nueva.Id, (await db.VersionesPropuestas.SingleAsync(x => x.PropuestaId == data.Propuesta && x.EsActual)).Id);
        Assert.False((await db.VersionesPropuestas.SingleAsync(x => x.Id == data.Version)).EsActual);
        Assert.Null(await repo.GetByIdAsync(int.MaxValue));
    }

    [Fact]
    public async Task Pilotos_CreaConsultaYDesactiva()
    {
        await using var db = database.CrearContexto();
        var data = await db.PropuestaAsync();
        var repo = db.Repository<PilotosRepository>();
        var piloto = await repo.CreateAsync(data.Ciclo, new() { VersionPropuestaId = data.Version });
        Assert.NotNull(piloto);
        Assert.True(await repo.ExistsAsync(piloto.Id));
        Assert.True(await repo.ExistsByVersionPropuestaAsync(data.Version));
        Assert.NotNull(await repo.GetDetailAsync(piloto.Id));
        Assert.Contains(await repo.GetAllAsync(new()), x => x.Id == piloto.Id);
        Assert.True(await repo.UpdateAsync(piloto.Id, new() { Activo = false }));
        Assert.False(await repo.ExistsAsync(piloto.Id));
    }
}
