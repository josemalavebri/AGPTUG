using AGPTUG.Data.Repositories.GestionAcademica.Implementations;
using AGPTUG.Data.Persistence.Entities.GestionAcademica;
using AGPTUG.Tests.Integration.Data.Infrastructure;
using Microsoft.EntityFrameworkCore;
using AGPTUG.Business.Services.GestionAcademica.Implementations;
using AGPTUG.Business.Validations.GestionAcademica.Propuestas;
using AGPTUG.Business.Common.Exceptions;
using AGPTUG.Data.Repositories.GestionInvestigacion.Implementations;
using AGPTUG.Data.Repositories.RevisionAcademica.Implementations;
using AGPTUG.Data.Repositories.Dashboard.Implementations;
using AGPTUG.Data.Repositories.GestionUsuarios.Implementations;
using AGPTUG.Business.Services.GestionUsuarios.Implementations;
using AGPTUG.Business.Validations.GestionUsuarios;
using AGPTUG.Business.Validations.GestionAcademica.Estudiantes;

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
        var created = await repo.CreateAsync(new() { Cedula = cedula, Nombres = "Ana", Apellidos = "Pérez", CorreoPersonal = cedula + "@example.test", CorreoInstitucional = cedula + "@example.test", Telefono = "0912345678", CarreraId = original.Persona.CarreraId });
        Assert.NotNull(created);
        Assert.True(await repo.ExistsAsync(created.Id));
        Assert.True(await repo.ExistsByCedulaAsync(cedula));
        Assert.Equal(created.Id, (await repo.GetByCedulaAsync(cedula))!.Id);
        Assert.NotNull(await repo.UpdateAsync(created.Id, new() { Cedula = cedula, Nombres = "María", Apellidos = "Pérez", CorreoPersonal = cedula + "@example.test", CorreoInstitucional = cedula + "@example.test", Telefono = "0912345678", CarreraId = original.Persona.CarreraId }));
        Assert.Equal("María", (await repo.GetByIdAsync(created.Id))!.Nombres);
        Assert.Contains(await repo.GetAllAsync(new()), x => x.Id == created.Id);
        Assert.Null(await repo.GetByIdAsync(int.MaxValue));
    }

    [Fact]
    public async Task Estudiantes_SelectorFiltraActivosYDevuelveCincoMasRecientes()
    {
        await using var db = database.CrearContexto();
        var repo = db.Repository<EstudiantesRepository>();
        var nombre = RepositoryScenario.Nombre();
        var ids = new List<int>();
        for (var indice = 0; indice < 7; indice++)
        {
            var cedula = RepositoryScenario.Cedula();
            var estudiante = await repo.CreateAsync(new()
            {
                Cedula = cedula, Nombres = nombre, Apellidos = "Prueba",
                CorreoPersonal = cedula + "@example.test",
                CorreoInstitucional = cedula + "@example.test",
                Telefono = "0912345678", CarreraId = 2
            });
            ids.Add(estudiante!.Id);
        }
        await repo.DeleteAsync(ids[^1]);

        var resultado = await repo.GetParaSelectorAsync(nombre);

        Assert.Equal(ids.Skip(1).Take(5).Reverse(), resultado.Select(e => e.Id));
        Assert.DoesNotContain(resultado, e => e.Id == ids[^1]);
        Assert.Equal(6, (await repo.GetAllAsync(new() { Buscar = nombre })).Count);
    }

    [Fact]
    public async Task Estudiantes_DesactivaEstudianteYPersonaAlEliminar()
    {
        await using var db = database.CrearContexto();
        var cedula = RepositoryScenario.Cedula();
        var correo = RepositoryScenario.Nombre() + "@example.test";
        var repo = db.Repository<EstudiantesRepository>();
        var creado = await repo.CreateAsync(new()
        {
            Cedula = cedula, Nombres = "Ana", Apellidos = "Pérez",
            CorreoPersonal = correo, CorreoInstitucional = correo,
            Telefono = "0912345678", CarreraId = 2
        });

        Assert.NotNull(creado);
        Assert.True(await repo.DeleteAsync(creado.Id));
        Assert.Null(await repo.GetByIdAsync(creado.Id));
        Assert.False(await repo.DeleteAsync(creado.Id));

        await using var lectura = database.CrearContexto();
        var estudiante = await lectura.Estudiantes.IgnoreQueryFilters()
            .Include(e => e.Persona).SingleAsync(e => e.Id == creado.Id);
        Assert.False(estudiante.Activo);
        Assert.False(estudiante.Persona.Activo);
    }

    [Fact]
    public async Task Estudiantes_ActualizaDatosYConservaEstadoCuandoElJsonIncluyeActivo()
    {
        await using var db = database.CrearContexto();
        var cedula = RepositoryScenario.Cedula();
        var correo = RepositoryScenario.Nombre() + "@example.test";
        var repo = db.Repository<EstudiantesRepository>();
        var creado = await repo.CreateAsync(new()
        {
            Cedula = cedula, Nombres = "Ana", Apellidos = "Pérez",
            CorreoPersonal = correo, CorreoInstitucional = correo,
            Telefono = "0912345678", CarreraId = 2
        });

        Assert.NotNull(creado);
        var json = JsonSerializer.Serialize(new
        {
            cedula, nombres = "María", apellidos = "Pérez",
            correoPersonal = correo, correoEstudiantil = correo,
            telefono = "0912345678", carreraId = 2, activo = false
        });
        var solicitud = JsonSerializer.Deserialize<EstudianteUpdateRequestDto>(
            json, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        Assert.NotNull(solicitud);
        Assert.NotNull(await repo.UpdateAsync(creado.Id, solicitud));

        await using var lectura = database.CrearContexto();
        var estudiante = await lectura.Estudiantes.IgnoreQueryFilters()
            .Include(e => e.Persona).SingleAsync(e => e.Id == creado.Id);
        Assert.Equal("María", estudiante.Persona.Nombres);
        Assert.True(estudiante.Activo);
        Assert.True(estudiante.Persona.Activo);
    }

    [Fact]
    public async Task Estudiantes_NoPermiteDesactivarConPropuesta()
    {
        await using var db = database.CrearContexto();
        var data = await db.PropuestaAsync();
        var servicio = new EstudiantesService(db.Repository<EstudiantesRepository>(),
            new EstudiantesBusinessValidator(), db.Repository<UsuariosRepository>());

        var error = await Assert.ThrowsAsync<BusinessException>(() => servicio.DeleteAsync(data.Estudiante));

        Assert.Equal(AGPTUG.Shared.Enums.ErrorCode.Conflict, error.Code);
        var estudiante = await db.Estudiantes.Include(e => e.Persona)
            .SingleAsync(e => e.Id == data.Estudiante);
        Assert.True(estudiante.Activo);
        Assert.True(estudiante.Persona.Activo);
    }

    [Fact]
    public async Task Estudiantes_IdInexistente_EmiteNotFound()
    {
        await using var db = database.CrearContexto();
        var servicio = new EstudiantesService(db.Repository<EstudiantesRepository>(),
            new EstudiantesBusinessValidator(), db.Repository<UsuariosRepository>());

        var error = await Assert.ThrowsAsync<BusinessException>(() => servicio.DeleteAsync(int.MaxValue));
        Assert.Equal(AGPTUG.Shared.Enums.ErrorCode.NotFound, error.Code);
    }

    [Fact]
    public async Task EstudianteNoPuedeCrearUsuario()
    {
        await using var db = database.CrearContexto();
        var cedula = RepositoryScenario.Cedula();
        var personal = RepositoryScenario.Nombre() + "@example.test";
        var estudiantil = RepositoryScenario.Nombre() + "@example.test";
        var estudiante = await db.Repository<EstudiantesRepository>().CreateAsync(new()
        {
            Cedula = cedula, Nombres = "Ana", Apellidos = "Pérez",
            CorreoPersonal = personal, CorreoInstitucional = estudiantil,
            Telefono = "0912345678", CarreraId = 2
        });
        var servicio = new UsuariosService(db.Repository<UsuariosRepository>(),
            new UsuariosBusinessValidator(), db.Repository<EstudiantesRepository>());
        var error = await Assert.ThrowsAsync<BusinessException>(() => servicio.CreateAsync(new()
        {
            Cedula = cedula, Nombres = "Ana", Apellidos = "Pérez",
            CorreoPersonal = personal, CorreoInstitucional = estudiantil,
            Telefono = "0912345678", CarreraId = 2,
            Password = "Clave123", RolesIds = [1]
        }));

        Assert.NotNull(estudiante);
        Assert.Equal(AGPTUG.Shared.Enums.ErrorCode.Conflict, error.Code);
        Assert.False(await db.Usuarios.AnyAsync(u => u.Persona.Cedula == cedula));
    }

    [Fact]
    public async Task UsuarioNoPuedeRegistrarseComoEstudiante()
    {
        await using var db = database.CrearContexto();
        var usuario = await db.UsuarioAsync();
        var persona = usuario.Persona;
        var servicio = new EstudiantesService(db.Repository<EstudiantesRepository>(),
            new EstudiantesBusinessValidator(), db.Repository<UsuariosRepository>());

        var error = await Assert.ThrowsAsync<BusinessException>(() => servicio.CreateAsync(new()
        {
            Cedula = persona.Cedula, Nombres = persona.Nombres, Apellidos = persona.Apellidos,
            CorreoPersonal = persona.CorreoPersonal,
            CorreoInstitucional = RepositoryScenario.Nombre() + "@example.test",
            Telefono = persona.Telefono, CarreraId = persona.CarreraId
        }));

        Assert.Equal(AGPTUG.Shared.Enums.ErrorCode.Conflict, error.Code);
        Assert.False(await db.Estudiantes.AnyAsync(e => e.PersonaId == persona.Id));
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
        Assert.True(await repo.UpdateAsync(data.Propuesta, new()
        {
            EstudiantesIds = [data.Estudiante],
            SublineaInvestigacionId = 1,
            Titulo = "Segunda versión",
            ObjetivoGeneral = "Objetivo",
            ObjetivosEspecificos = "Específicos",
            Alcance = "Alcance"
        }));
        Assert.True(await repo.DeleteAsync(data.Propuesta));
        Assert.False(await repo.ExistsAsync(data.Propuesta));
        Assert.Null(await repo.GetByIdAsync(data.Propuesta));

        await using var lectura = database.CrearContexto();
        Assert.Empty(await lectura.VersionesPropuestas
            .Where(v => v.PropuestaId == data.Propuesta).ToListAsync());
        Assert.Empty(await lectura.VersionesPropuestas
            .Include(v => v.Propuesta)
            .Where(v => v.PropuestaId == data.Propuesta).ToListAsync());
        var versiones = await lectura.VersionesPropuestas.IgnoreQueryFilters()
            .Where(v => v.PropuestaId == data.Propuesta).ToListAsync();
        Assert.Equal(2, versiones.Count);
        Assert.All(versiones, version => Assert.False(version.Activo));
        Assert.Empty(await lectura.ParticipacionesPropuestas
            .Where(p => p.PropuestaId == data.Propuesta).ToListAsync());
        Assert.All(await lectura.ParticipacionesPropuestas.IgnoreQueryFilters()
            .Where(p => p.PropuestaId == data.Propuesta).ToListAsync(),
            participacion => Assert.False(participacion.Activo));
        Assert.False((await lectura.Propuestas.IgnoreQueryFilters()
            .SingleAsync(p => p.Id == data.Propuesta)).Activo);
        Assert.False(await repo.DeleteAsync(data.Propuesta));
    }

    [Fact]
    public async Task Versiones_CuandoPropuestaInactiva_OcultaVersionActiva()
    {
        await using var db = database.CrearContexto();
        var data = await db.PropuestaAsync();
        Assert.True(await db.VersionesPropuestas.AnyAsync(v => v.Id == data.Version));

        await db.Propuestas.Where(p => p.Id == data.Propuesta)
            .ExecuteUpdateAsync(setters => setters.SetProperty(p => p.Activo, false));

        await using var lectura = database.CrearContexto();
        Assert.Empty(await lectura.VersionesPropuestas
            .Where(v => v.PropuestaId == data.Propuesta).ToListAsync());
        Assert.Empty(await lectura.VersionesPropuestas
            .Include(v => v.Propuesta)
            .Where(v => v.PropuestaId == data.Propuesta).ToListAsync());
        Assert.True((await lectura.VersionesPropuestas.IgnoreQueryFilters()
            .SingleAsync(v => v.Id == data.Version)).Activo);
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

        var service = CrearServicioPropuestas(db);
        await Assert.ThrowsAsync<BusinessException>(() => service.DeleteAsync(piloto.Propuesta));
        Assert.True(await db.Propuestas.AsNoTracking().AnyAsync(p => p.Id == piloto.Propuesta && p.Activo));
    }

    [Fact]
    public async Task DeleteAsync_ConAsignacion_DevuelveConflictoYSinAsignacionDesactiva()
    {
        await using var db = database.CrearContexto();
        var asignada = await db.PropuestaAsync();
        var sinAsignar = await db.PropuestaAsync();
        var revisor = await db.UsuarioAsync();
        var asignacion = await db.Repository<AsignacionesRepository>().CreateAsync(new()
        {
            PropuestaId = asignada.Propuesta,
            UsuarioId = revisor.Id
        });
        Assert.NotNull(asignacion);
        var service = CrearServicioPropuestas(db);

        var error = await Assert.ThrowsAsync<BusinessException>(() => service.DeleteAsync(asignada.Propuesta));
        Assert.Equal(AGPTUG.Shared.Enums.ErrorCode.Conflict, error.Code);
        Assert.True(await service.DeleteAsync(sinAsignar.Propuesta));

        Assert.True(await db.Propuestas.AsNoTracking().AnyAsync(p => p.Id == asignada.Propuesta && p.Activo));
        Assert.True(await db.Propuestas.IgnoreQueryFilters().AsNoTracking()
            .AnyAsync(p => p.Id == sinAsignar.Propuesta && !p.Activo));
    }

    [Fact]
    public async Task DeleteAsync_ConRevisionDeAsignacionInactiva_ConservaPropuesta()
    {
        await using var db = database.CrearContexto();
        var propuesta = await db.PropuestaAsync();
        var revisor = await db.UsuarioAsync();
        var asignacion = await db.Repository<AsignacionesRepository>().CreateAsync(new()
        {
            PropuestaId = propuesta.Propuesta,
            UsuarioId = revisor.Id
        });
        Assert.NotNull(asignacion);
        await db.Asignaciones.Where(a => a.Id == asignacion.Id)
            .ExecuteUpdateAsync(setters => setters.SetProperty(a => a.Activo, false));

        var error = await Assert.ThrowsAsync<BusinessException>(() =>
            CrearServicioPropuestas(db).DeleteAsync(propuesta.Propuesta));
        Assert.Equal(AGPTUG.Shared.Enums.ErrorCode.Conflict, error.Code);
        Assert.True(await db.Propuestas.AsNoTracking()
            .AnyAsync(p => p.Id == propuesta.Propuesta && p.Activo));
    }

    private static PropuestasService CrearServicioPropuestas(
        AGPTUG.Data.Persistence.Context.AGPTUGDbContext db) =>
        new(
            db.Repository<PropuestasRepository>(),
            db.Repository<CiclosAcademicosRepository>(),
            db.Repository<EstudiantesRepository>(),
            db.Repository<LineasInvestigacionRepository>(),
            db.Repository<PilotosRepository>(),
            db.Repository<AsignacionesRepository>(),
            new PropuestaBusinessValidator());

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
        var usuario = await db.UsuarioAsync();
        var asignacion = await db.Repository<AsignacionesRepository>()
            .CreateAsync(new() { PropuestaId = data.Propuesta, UsuarioId = usuario.Id });
        Assert.NotNull(asignacion);

        var detalle = await repo.GetDetailAsync(data.Propuesta);
        Assert.NotNull(detalle);
        var version = Assert.Single(detalle.PropuestaOriginal.Versiones);
        Assert.Equal(data.Version, version.Id);
        var revision = Assert.Single(version.Revisiones);
        Assert.Equal(asignacion.Id, revision.AsignacionId);
        Assert.Equal($"{usuario.Persona.Nombres} {usuario.Persona.Apellidos}", revision.Revisor);
        Assert.Equal("Se comienza el proceso de revisión", Assert.Single(revision.Observaciones).Contenido);
        Assert.Null(await repo.GetDetailAsync(int.MaxValue));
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
