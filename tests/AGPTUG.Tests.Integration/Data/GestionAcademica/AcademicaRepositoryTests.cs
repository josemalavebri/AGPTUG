using AGPTUG.Data.Repositories.GestionAcademica.Implementations;
using AGPTUG.Data.Persistence.Entities.GestionAcademica;
using AGPTUG.Tests.Integration.Data.Infrastructure;
using Microsoft.EntityFrameworkCore;
using AGPTUG.Business.Services.GestionAcademica.Implementations;
using AGPTUG.Business.Validations.GestionAcademica.Propuestas;
using AGPTUG.Business.Common.Exceptions;
using AGPTUG.Data.Repositories.GestionInvestigacion.Implementations;
using AGPTUG.Data.Repositories.Dashboard.Implementations;
using AGPTUG.Data.Repositories.GestionUsuarios.Implementations;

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
        var original = await db.Estudiantes.Include(x => x.Persona).SingleAsync(x => x.Id == data.Estudiante);
        Assert.True(await repo.HasParticipationInCycleAsync(original.Id, data.Ciclo));
        Assert.False(await repo.HasParticipationInCycleAsync(original.Id, int.MaxValue));
        var cedula = RepositoryScenario.Cedula();
        var created = await repo.CreateAsync(new() { Cedula = cedula, Nombres = "Ana", Apellidos = "Pérez", CorreoPersonal = cedula + "@example.test", CorreoEstudiantil = cedula + "@example.test", Telefono = "0912345678", CarreraId = original.Persona.CarreraId });
        Assert.NotNull(created);
        Assert.True(await repo.ExistsAsync(created.Id));
        Assert.True(await repo.ExistsByCedulaAsync(cedula));
        Assert.Equal(created.Id, (await repo.GetByCedulaAsync(cedula))!.Id);
        Assert.NotNull(await repo.UpdateAsync(created.Id, new() { Cedula = cedula, Nombres = "María", Apellidos = "Pérez", CorreoPersonal = cedula + "@example.test", CorreoEstudiantil = cedula + "@example.test", Telefono = "0912345678", CarreraId = original.Persona.CarreraId }));
        Assert.Equal("María", (await repo.GetByIdAsync(created.Id))!.Nombres);
        Assert.Contains(await repo.GetAllAsync(new()), x => x.Id == created.Id);
        Assert.Null(await repo.GetByIdAsync(int.MaxValue));
    }

    [Fact]
    public async Task EstudianteYUsuario_CompartenPersonaYCorreos()
    {
        await using var db = database.CrearContexto();
        var cedula = RepositoryScenario.Cedula();
        var personal = RepositoryScenario.Nombre() + "@example.test";
        var estudiantil = RepositoryScenario.Nombre() + "@example.test";
        var estudiante = await db.Repository<EstudiantesRepository>().CreateAsync(new()
        {
            Cedula = cedula, Nombres = "Ana", Apellidos = "Pérez",
            CorreoPersonal = personal, CorreoEstudiantil = estudiantil,
            Telefono = "0912345678", CarreraId = 2
        });
        var usuario = await db.Repository<UsuariosRepository>().CreateAsync(new()
        {
            Cedula = cedula, Nombres = "Ana", Apellidos = "Pérez",
            CorreoPersonal = personal, CorreoEstudiantil = estudiantil,
            Telefono = "0912345678", CarreraId = 2,
            Password = "Clave123", RolesIds = [1]
        });

        Assert.NotNull(estudiante);
        Assert.NotNull(usuario);
        Assert.Equal(1, await db.Personas.CountAsync(p => p.Cedula == cedula));
        var persona = await db.Personas.SingleAsync(p => p.Cedula == cedula);
        Assert.Equal(persona.Id, await db.Estudiantes.Where(e => e.Id == estudiante!.Id)
            .Select(e => e.PersonaId).SingleAsync());
        Assert.Equal(persona.Id, await db.Usuarios.Where(u => u.Id == usuario!.Id)
            .Select(u => u.PersonaId).SingleAsync());
        Assert.Equal(personal, persona.CorreoPersonal);
        Assert.Equal(estudiantil, persona.CorreoEstudiantil);

        var personalNuevo = RepositoryScenario.Nombre() + "@example.test";
        var estudiantilNuevo = RepositoryScenario.Nombre() + "@example.test";
        await db.Repository<EstudiantesRepository>().UpdateAsync(estudiante!.Id, new()
        {
            Cedula = cedula, Nombres = "Ana", Apellidos = "Pérez",
            CorreoPersonal = personalNuevo, CorreoEstudiantil = estudiantilNuevo,
            Telefono = "0912345678", CarreraId = 2, Activo = true
        });
        await using var lectura = database.CrearContexto();
        var detalleUsuario = await lectura.Repository<UsuariosRepository>().GetByIdAsync(usuario!.Id);
        Assert.Equal(personalNuevo, detalleUsuario!.CorreoPersonal);
        Assert.Equal(estudiantilNuevo, detalleUsuario.CorreoEstudiantil);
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
    public async Task Propuestas_Actualizar_CreaVersionYGuardaParticipantes()
    {
        await using var db = database.CrearContexto();
        var data = await db.PropuestaAsync();
        var solicitud = new AGPTUG.Models.GestionAcademica.Propuestas.Request.PropuestaUpdateRequestDto
        {
            EstudiantesIds = [data.Estudiante],
            SublineaInvestigacionId = 1,
            Titulo = "Título actualizado",
            ObjetivoGeneral = "Nuevo objetivo",
            ObjetivosEspecificos = "Nuevos objetivos",
            Alcance = "Nuevo alcance",
            TieneDocenteAuspiciante = true,
            DocenteAuspicia = "Docente de prueba"
        };

        Assert.True(await db.Repository<PropuestasRepository>().UpdateAsync(data.Propuesta, solicitud));

        await using var lectura = database.CrearContexto();
        var versiones = await lectura.VersionesPropuestas
            .Where(v => v.PropuestaId == data.Propuesta)
            .OrderBy(v => v.NumeroVersion).ToListAsync();
        Assert.Equal(2, versiones.Count);
        Assert.False(versiones[0].EsActual);
        Assert.True(versiones[1].EsActual);
        Assert.Equal("Título actualizado", versiones[1].Titulo);
        Assert.Equal("Docente de prueba", versiones[1].DocenteAuspicia);
        Assert.Equal(data.Version, versiones[1].VersionAnteriorId);
        Assert.Single(await lectura.ParticipacionesPropuestas
            .Where(p => p.PropuestaId == data.Propuesta).ToListAsync());
    }

    [Fact]
    public async Task Piloto_ConDerivada_SeDetectaAntesDeDesactivar()
    {
        await using var db = database.CrearContexto();
        var piloto = await db.PropuestaAsync(piloto: true);
        var derivada = await db.PropuestaAsync();
        var propuestaDerivada = await db.Propuestas.SingleAsync(p => p.Id == derivada.Propuesta);
        propuestaDerivada.PropuestaPilotoAntecedenteId = piloto.Propuesta;
        await db.SaveChangesAsync();

        Assert.True(await db.Repository<PropuestasRepository>()
            .HasDerivedProposalsAsync(piloto.Propuesta));

        var service = new PropuestasService(
            db.Repository<PropuestasRepository>(),
            db.Repository<CiclosAcademicosRepository>(),
            db.Repository<EstudiantesRepository>(),
            db.Repository<LineasInvestigacionRepository>(),
            db.Repository<PilotosRepository>(),
            new PropuestaBusinessValidator());
        await Assert.ThrowsAsync<BusinessException>(() => service.DeleteAsync(piloto.Propuesta));
        Assert.True(await db.Propuestas.AsNoTracking().AnyAsync(p => p.Id == piloto.Propuesta && p.Activo));
    }

    [Fact]
    public async Task Piloto_ConDerivada_VigenteSigueDisponibleEnPanel()
    {
        await using var db = database.CrearContexto();
        var piloto = await db.PropuestaAsync(piloto: true);
        var derivada = await db.PropuestaAsync();
        await using var transaction = await db.Database.BeginTransactionAsync();
        var propuestaDerivada = await db.Propuestas.SingleAsync(p => p.Id == derivada.Propuesta);
        propuestaDerivada.PropuestaPilotoAntecedenteId = piloto.Propuesta;
        await db.SaveChangesAsync();
        await db.CiclosAcademicos.Where(c => c.EstadoCicloId == 1)
            .ExecuteUpdateAsync(setters => setters.SetProperty(c => c.EstadoCicloId, 2));
        await db.CiclosAcademicos.Where(c => c.Id == piloto.Ciclo)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(c => c.EstadoCicloId, 1)
                .SetProperty(c => c.FechaInicio, new DateOnly(2099, 1, 1))
                .SetProperty(c => c.FechaFin, new DateOnly(2099, 12, 31)));

        Assert.True(await db.Repository<PilotosRepository>()
            .ExistsDisponibleAsync(piloto.Propuesta, piloto.Ciclo));
        var panel = await db.Repository<DashboardAcademicoRepository>().GetDashboardAcademicoAsync();
        Assert.True(panel.Resumen.PilotosDisponiblesParaConversion >= 1);
        await transaction.RollbackAsync();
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
    public async Task Pilotos_ConsultaYDesactivaConLaPropuesta()
    {
        await using var db = database.CrearContexto();
        var data = await db.PropuestaAsync(piloto: true);
        var repo = db.Repository<PilotosRepository>();
        Assert.True(await repo.ExistsAsync(data.Propuesta));
        Assert.NotNull(await repo.GetDetailAsync(data.Propuesta));
        Assert.Contains(await repo.GetAllAsync(new()), x => x.Id == data.Propuesta);
        var titulo = await db.VersionesPropuestas
            .Where(x => x.Id == data.Version)
            .Select(x => x.Titulo)
            .SingleAsync();
        Assert.Contains(await repo.GetAllAsync(new() { Buscar = titulo }),
            x => x.Id == data.Propuesta);
        Assert.DoesNotContain(await repo.GetAllAsync(new() { Buscar = "sin-coincidencia-" + Guid.NewGuid() }),
            x => x.Id == data.Propuesta);
        Assert.True(await db.Repository<PropuestasRepository>().DeleteAsync(data.Propuesta));
        Assert.False(await repo.ExistsAsync(data.Propuesta));
        Assert.False(await repo.ExistsDisponibleAsync(data.Propuesta, data.Ciclo));
    }

    [Fact]
    public async Task Piloto_DespuesDeTresCiclos_NoEstaDisponible()
    {
        await using var db = database.CrearContexto();
        var data = await db.PropuestaAsync(piloto: true);
        var pilotoId = data.Propuesta;

        var ciclos = Enumerable.Range(2027, 3)
            .Select(anio => new CicloAcademico
            {
                Nombre = RepositoryScenario.Nombre(),
                FechaInicio = new DateOnly(anio, 1, 1),
                FechaFin = new DateOnly(anio, 12, 31),
                EstadoCicloId = 2
            })
            .ToList();
        db.CiclosAcademicos.AddRange(ciclos);
        await db.SaveChangesAsync();

        Assert.False(await db.Repository<PilotosRepository>()
            .ExistsDisponibleAsync(pilotoId, ciclos[^1].Id));
    }
}
