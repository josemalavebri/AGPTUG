using AGPTUG.Data.Repositories.Auth.Implementations;
using AGPTUG.Data.Repositories.GestionUsuarios.Implementations;
using AGPTUG.Data.Repositories.GestionAcademica.Implementations;
using AGPTUG.Business.Services.GestionUsuarios.Implementations;
using AGPTUG.Business.Validations.GestionUsuarios;
using AGPTUG.Business.Common.Exceptions;
using AGPTUG.Tests.Integration.Data.Infrastructure;
using Microsoft.EntityFrameworkCore;
using AGPTUG.Models.GestionUsuarios.Usuarios.Request;
using AGPTUG.Models.Common.Query;

namespace AGPTUG.Tests.Integration.Data.GestionUsuarios;

[Collection("SqlServer"), Trait("Category", "Persistence")]
public sealed class UsuariosRepositoryTests(SqlServerFixture database)
{
    [Fact]
    public async Task GetAllAsync_OrdenaPorFechaCreacionEnAmbosSentidos()
    {
        await using var db = database.CrearContexto();
        var antiguo = await db.UsuarioAsync();
        var reciente = await db.UsuarioAsync();
        antiguo.FechaCreacion = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        reciente.FechaCreacion = new DateTime(2021, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        await db.SaveChangesAsync();

        var repo = db.Repository<UsuariosRepository>();
        var descendente = (await repo.GetAllAsync(new UsuarioQueryDto { PageSize = 100 })).Items.ToList();
        var ascendente = (await repo.GetAllAsync(new UsuarioQueryDto
        {
            Orden = EOrderDirection.Asc, PageSize = 100
        })).Items.ToList();

        Assert.True(descendente.FindIndex(x => x.Id == reciente.Id) <
            descendente.FindIndex(x => x.Id == antiguo.Id));
        Assert.True(ascendente.FindIndex(x => x.Id == antiguo.Id) <
            ascendente.FindIndex(x => x.Id == reciente.Id));
    }

    [Fact]
    public async Task GetAllAsync_FiltraBuscaYPaginaAntesDeProyectar()
    {
        await using var db = database.CrearContexto();
        var usuario = await db.UsuarioAsync();
        var repo = db.Repository<UsuariosRepository>();

        var result = await repo.GetAllAsync(new UsuarioQueryDto
        {
            Buscar = usuario.Persona.Cedula,
            TienePerfilDocente = false,
            RolId = 1,
            PageSize = 1
        });

        Assert.Equal(1, result.TotalRecords);
        Assert.Equal(1, result.TotalPages);
        Assert.Equal(usuario.Id, Assert.Single(result.Items).Id);
        Assert.False(result.HasNextPage);
    }

    [Fact]
    public async Task GetAllAsync_ExcluyeVinculoActivoConRolInactivo()
    {
        await using var db = database.CrearContexto();
        await using var transaction = await db.Database.BeginTransactionAsync();
        var usuario = await db.UsuarioAsync();
        var repo = db.Repository<UsuariosRepository>();
        var query = new UsuarioQueryDto { Buscar = usuario.Persona.Cedula, RolId = 1 };

        Assert.Equal(usuario.Id, Assert.Single((await repo.GetAllAsync(query)).Items).Id);

        var rol = await db.Roles.SingleAsync(r => r.Id == query.RolId);
        rol.Activo = false;
        await db.SaveChangesAsync();

        var resultado = await repo.GetAllAsync(query);
        Assert.Empty(resultado.Items);
        Assert.Equal(0, resultado.TotalRecords);
    }

    [Fact]
    public async Task CrearUsuario_ConPerfilDocente_GuardaAmbosYLasAreas()
    {
        await using var db = database.CrearContexto();
        var existente = await db.UsuarioAsync();
        var tipoId = await db.TiposTrabajosTitulacion.Select(x => x.Id).FirstAsync();
        var areaId = await db.AreasConocimiento.Select(x => x.Id).FirstAsync();
        var cedula = RepositoryScenario.Cedula();

        var creado = await db.Repository<UsuariosRepository>().CreateAsync(new()
        {
            Cedula = cedula, Nombres = "Ana", Apellidos = "Pérez",
            CorreoPersonal = RepositoryScenario.Nombre() + "@example.test",
            Telefono = "0912345678", CarreraId = existente.Persona.CarreraId,
            Password = "Clave123", RolesIds = [1],
            PerfilDocente = new()
            {
                TituloTercerNivel = "Ingeniería",
                TipoTrabajoTitulacionId = tipoId,
                AreasConocimientoIds = [areaId]
            }
        });

        Assert.NotNull(creado);
        var usuario = await db.Usuarios.AsNoTracking()
            .Include(x => x.Persona).ThenInclude(x => x.PerfilDocente)
            .ThenInclude(x => x!.AreasConocimiento)
            .SingleAsync(x => x.Id == creado.Id);
        Assert.Equal("Ingeniería", usuario.Persona.PerfilDocente!.TituloTercerNivel);
        Assert.Contains(usuario.Persona.PerfilDocente.AreasConocimiento,
            x => x.AreaConocimientoId == areaId);
    }

    [Fact]
    public async Task CrearUsuario_ConAreaInexistente_NoGuardaUsuarioNiPerfil()
    {
        await using var db = database.CrearContexto();
        var existente = await db.UsuarioAsync();
        var tipoId = await db.TiposTrabajosTitulacion.Select(x => x.Id).FirstAsync();
        var cedula = RepositoryScenario.Cedula();
        var servicio = new UsuariosService(db.Repository<UsuariosRepository>(),
            new UsuariosBusinessValidator(), db.Repository<EstudiantesRepository>());

        var error = await Assert.ThrowsAsync<BusinessException>(() => servicio.CreateAsync(new()
        {
            Cedula = cedula, Nombres = "Ana", Apellidos = "Pérez",
            CorreoPersonal = RepositoryScenario.Nombre() + "@example.test",
            Telefono = "0912345678", CarreraId = existente.Persona.CarreraId,
            Password = "Clave123", RolesIds = [1],
            PerfilDocente = new()
            {
                TituloTercerNivel = "Ingeniería",
                TipoTrabajoTitulacionId = tipoId,
                AreasConocimientoIds = [int.MaxValue]
            }
        }));

        Assert.Contains("perfilDocente.areasConocimientoIds", error.ValidationErrors!.Keys);
        Assert.False(await db.Personas.IgnoreQueryFilters().AnyAsync(x => x.Cedula == cedula));
    }

    [Fact]
    public async Task CrearUsuario_CuandoFallaLaPersistencia_NoGuardaAltaParcial()
    {
        await using var db = database.CrearContexto();
        var existente = await db.UsuarioAsync();
        var tipoId = await db.TiposTrabajosTitulacion.Select(x => x.Id).FirstAsync();
        var cedula = RepositoryScenario.Cedula();

        await Assert.ThrowsAnyAsync<Exception>(() => db.Repository<UsuariosRepository>().CreateAsync(new()
        {
            Cedula = cedula, Nombres = "Ana", Apellidos = "Pérez",
            CorreoPersonal = RepositoryScenario.Nombre() + "@example.test",
            Telefono = "0912345678", CarreraId = existente.Persona.CarreraId,
            Password = "Clave123", RolesIds = [1],
            PerfilDocente = new()
            {
                TituloTercerNivel = "Ingeniería",
                TipoTrabajoTitulacionId = tipoId,
                AreasConocimientoIds = [int.MaxValue]
            }
        }));

        await using var verificacion = database.CrearContexto();
        Assert.False(await verificacion.Personas.IgnoreQueryFilters().AnyAsync(x => x.Cedula == cedula));
    }

    [Fact]
    public async Task UsuarioSinPerfilDocente_ConsultaYActualizaDatosPersonales()
    {
        await using var db = database.CrearContexto();
        var usuario = await db.UsuarioAsync();
        var servicio = new PerfilUsuarioService(db.Repository<PerfilUsuarioRepository>());

        var perfil = await servicio.GetByUsuarioIdAsync(usuario.Id);
        Assert.NotNull(perfil);
        Assert.False(perfil.TienePerfilDocente);
        Assert.Equal(usuario.Persona.CorreoPersonal, perfil.CorreoPersonal);
        Assert.True(await servicio.UpdateAsync(usuario.Id, new()
        {
            Cedula = usuario.Persona.Cedula, Nombres = "Nombre nuevo", Apellidos = "Pérez",
            CorreoPersonal = usuario.Persona.CorreoPersonal, Telefono = usuario.Persona.Telefono
        }));
        Assert.Equal("Nombre nuevo", (await servicio.GetByUsuarioIdAsync(usuario.Id))!.Nombres);

        var error = await Assert.ThrowsAsync<BusinessException>(() => servicio.UpdatePasswordAsync(usuario.Id, new()
        {
            ContrasenaActual = "Incorrecta123", NuevaContrasena = "NuevaClave123",
            ConfirmarContrasena = "NuevaClave123"
        }));
        Assert.Equal(AGPTUG.Shared.Enums.ErrorCode.Validation, error.Code);
    }

    [Fact]
    public async Task Usuario_IdInexistente_EmiteNotFound()
    {
        await using var db = database.CrearContexto();
        var servicio = new UsuariosService(db.Repository<UsuariosRepository>(),
            new UsuariosBusinessValidator(), db.Repository<AGPTUG.Data.Repositories.GestionAcademica.Implementations.EstudiantesRepository>());

        var error = await Assert.ThrowsAsync<BusinessException>(() => servicio.DeleteAsync(int.MaxValue));
        Assert.Equal(AGPTUG.Shared.Enums.ErrorCode.NotFound, error.Code);
    }

    [Fact]
    public async Task Usuario_CuandoCedulaYaPerteneceAOtroUsuario_DevuelveErrorDeCampo()
    {
        await using var db = database.CrearContexto();
        var existente = await db.UsuarioAsync();
        var servicio = new UsuariosService(db.Repository<UsuariosRepository>(),
            new UsuariosBusinessValidator(), db.Repository<EstudiantesRepository>());

        var error = await Assert.ThrowsAsync<BusinessException>(() => servicio.CreateAsync(new()
        {
            Cedula = existente.Persona.Cedula, Nombres = "Otra", Apellidos = "Persona",
            CorreoPersonal = RepositoryScenario.Nombre() + "@example.test",
            Telefono = "0912345678", CarreraId = existente.Persona.CarreraId,
            Password = "Clave123", RolesIds = [1]
        }));

        Assert.Equal(AGPTUG.Shared.Enums.ErrorCode.Validation, error.Code);
        Assert.Contains("cedula", error.ValidationErrors!.Keys);
        Assert.Equal(1, await db.Usuarios.IgnoreQueryFilters()
            .CountAsync(x => x.PersonaId == existente.PersonaId));
    }

    [Fact]
    public async Task Usuario_CuandoCorreosYaPertenecenAOtraPersona_DevuelveErroresDeCampo()
    {
        await using var db = database.CrearContexto();
        var existente = await db.UsuarioAsync();
        existente.Persona.CorreoInstitucional = RepositoryScenario.Nombre() + "@example.test";
        await db.SaveChangesAsync();
        var servicio = new UsuariosService(db.Repository<UsuariosRepository>(),
            new UsuariosBusinessValidator(), db.Repository<EstudiantesRepository>());

        var error = await Assert.ThrowsAsync<BusinessException>(() => servicio.CreateAsync(new()
        {
            Cedula = RepositoryScenario.Cedula(), Nombres = "Otra", Apellidos = "Persona",
            CorreoPersonal = existente.Persona.CorreoPersonal,
            CorreoInstitucional = existente.Persona.CorreoInstitucional,
            Telefono = "0912345678", CarreraId = existente.Persona.CarreraId,
            Password = "Clave123", RolesIds = [1]
        }));

        Assert.Equal(AGPTUG.Shared.Enums.ErrorCode.Validation, error.Code);
        Assert.Contains("correoPersonal", error.ValidationErrors!.Keys);
        Assert.Contains("correoInstitucional", error.ValidationErrors.Keys);
        Assert.Equal(1, await db.Personas.IgnoreQueryFilters()
            .CountAsync(x => x.CorreoPersonal == existente.Persona.CorreoPersonal));
    }

    [Fact]
    public async Task Usuario_ConPerfilDocenteActivo_NoSeDesactivaHastaDesactivarElPerfil()
    {
        await using var db = database.CrearContexto();
        var usuario = await db.UsuarioAsync();
        var tipo = await db.TiposTrabajosTitulacion.Select(x => x.Id).FirstAsync();
        var area = await db.AreasConocimiento.Select(x => x.Id).FirstAsync();
        var perfiles = db.Repository<PerfilDocenteRepository>();
        var perfil = await perfiles.CreateAsync(new()
        {
            PersonaId = usuario.PersonaId, TituloTercerNivel = "Ingeniería",
            TipoTrabajoTitulacionId = tipo, AreasConocimientoIds = [area]
        });
        Assert.NotNull(perfil);
        var servicio = new UsuariosService(db.Repository<UsuariosRepository>(),
            new UsuariosBusinessValidator(), db.Repository<EstudiantesRepository>());

        var error = await Assert.ThrowsAsync<BusinessException>(() => servicio.DeleteAsync(usuario.Id));
        Assert.Equal(AGPTUG.Shared.Enums.ErrorCode.Conflict, error.Code);
        Assert.NotNull(await servicio.GetByIdAsync(usuario.Id));

        Assert.True(await perfiles.DeleteAsync(perfil.Id));
        Assert.True(await servicio.DeleteAsync(usuario.Id));
        Assert.False((await db.Personas.IgnoreQueryFilters().SingleAsync(x => x.Id == usuario.PersonaId)).Activo);
    }

    [Fact]
    public async Task Usuario_ConAsignacionActivaORevisionPendiente_NoSeDesactivaHastaTerminarlas()
    {
        await using var db = database.CrearContexto();
        var usuario = await db.UsuarioAsync();
        var propuesta = await db.PropuestaAsync();
        var asignacion = new AGPTUG.Data.Persistence.Entities.RevisionAcademica.Asignacion
        {
            PropuestaId = propuesta.Propuesta, UsuarioId = usuario.Id,
            EstadoAsignacionId = 2, FechaAsignacion = DateTime.UtcNow
        };
        db.Asignaciones.Add(asignacion);
        await db.SaveChangesAsync();
        var servicio = new UsuariosService(db.Repository<UsuariosRepository>(),
            new UsuariosBusinessValidator(), db.Repository<EstudiantesRepository>());

        var errorAsignacion = await Assert.ThrowsAsync<BusinessException>(() => servicio.DeleteAsync(usuario.Id));
        Assert.Equal(AGPTUG.Shared.Enums.ErrorCode.Conflict, errorAsignacion.Code);
        Assert.NotNull(await servicio.GetByIdAsync(usuario.Id));

        asignacion.EstadoAsignacionId = 3;
        await db.SaveChangesAsync();
        var errorCambio = await Assert.ThrowsAsync<BusinessException>(() => servicio.DeleteAsync(usuario.Id));
        Assert.Equal(AGPTUG.Shared.Enums.ErrorCode.Conflict, errorCambio.Code);

        asignacion.FechaFinalizacion = DateTime.UtcNow;
        db.Revisiones.Add(new AGPTUG.Data.Persistence.Entities.RevisionAcademica.Revision
        {
            AsignacionId = asignacion.Id, VersionPropuestaId = propuesta.Version,
            EstadoRevisionId = 1
        });
        await db.SaveChangesAsync();
        var errorRevision = await Assert.ThrowsAsync<BusinessException>(() => servicio.DeleteAsync(usuario.Id));
        Assert.Equal(AGPTUG.Shared.Enums.ErrorCode.Conflict, errorRevision.Code);
        Assert.NotNull(await servicio.GetByIdAsync(usuario.Id));

        db.Revisiones.Add(new AGPTUG.Data.Persistence.Entities.RevisionAcademica.Revision
        {
            AsignacionId = asignacion.Id, VersionPropuestaId = propuesta.Version,
            EstadoRevisionId = 5, FechaRevision = DateTime.UtcNow.AddSeconds(1)
        });
        await db.SaveChangesAsync();
        Assert.True(await servicio.DeleteAsync(usuario.Id));
    }
    [Fact]
    public async Task Usuarios_CreaHashYRolesActualizaYDesactivaPersona()
    {
        await using var db = database.CrearContexto();
        var user = await db.UsuarioAsync();
        var repo = db.Repository<UsuariosRepository>();
        Assert.NotEqual("Clave123", user.ContrasenaHash);
        Assert.True(await repo.ExistsAsync(user.Id));
        Assert.Contains((await repo.GetAllAsync(new UsuarioQueryDto { PageSize = 100 })).Items, x => x.Id == user.Id);
        var detalle = await repo.GetByIdAsync(user.Id);
        Assert.NotNull(detalle);
        Assert.Single(detalle.Roles);
        Assert.Equal(user.PersonaId, detalle.PersonaId);
        Assert.Equal(user.FechaCreacion, detalle.FechaCreacion);
        Assert.NotEmpty(detalle.Carrera);
        Assert.DoesNotContain("ContrasenaHash", JsonSerializer.Serialize(detalle));
        var json = JsonSerializer.Serialize(new
        {
            nombres = "María", apellidos = "Pérez", correoPersonal = user.Persona.CorreoPersonal,
            telefono = user.Persona.Telefono, carreraId = user.Persona.CarreraId,
            rolesIds = new[] { 1, 2 }, activo = false
        });
        var solicitud = JsonSerializer.Deserialize<UsuarioUpdateRequestDto>(
            json, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        Assert.NotNull(solicitud);
        Assert.NotNull(await repo.UpdateAsync(user.Id, solicitud));
        await using var lectura = database.CrearContexto();
        var actualizado = await lectura.Usuarios.IgnoreQueryFilters().Include(u => u.Persona)
            .SingleAsync(u => u.Id == user.Id);
        Assert.Equal("María", actualizado.Persona.Nombres);
        Assert.True(actualizado.Activo);
        Assert.True(actualizado.Persona.Activo);
        Assert.Equal(2, (await repo.GetByIdAsync(user.Id))!.Roles.Count);
        Assert.True(await repo.DeleteAsync(user.Id));
        Assert.Null(await repo.GetByIdAsync(user.Id));
        Assert.False((await db.Personas.IgnoreQueryFilters().SingleAsync(x => x.Id == user.PersonaId)).Activo);
        Assert.False(await repo.DeleteAsync(user.Id));
    }

    [Fact]
    public async Task Roles_ProyectaCatalogoYDevuelveNullSiNoExiste()
    {
        await using var db = database.CrearContexto();
        var repo = db.Repository<RolesRepository>();
        var roles = await repo.GetAllAsync();
        Assert.NotEmpty(roles);
        Assert.Equal(roles[0].Nombre, (await repo.GetByIdAsync(roles[0].Id))!.Nombre);
        Assert.Null(await repo.GetByIdAsync(int.MaxValue));
    }

    [Fact]
    public async Task PerfilDocente_CreaRelacionesYActualizaAreas()
    {
        await using var db = database.CrearContexto();
        var user = await db.UsuarioAsync();
        var repo = db.Repository<PerfilDocenteRepository>();
        var tipo = await db.TiposTrabajosTitulacion.Select(x => x.Id).FirstAsync();
        var areas = await db.AreasConocimiento.Take(2).Select(x => x.Id).ToListAsync();
        var cedulaEstudiante = RepositoryScenario.Cedula();
        var correoEstudiante = RepositoryScenario.Nombre() + "@example.test";
        var estudiante = await db.Repository<EstudiantesRepository>().CreateAsync(new()
        {
            Cedula = cedulaEstudiante, Nombres = "Ana", Apellidos = "Pérez",
            CorreoPersonal = correoEstudiante, CorreoInstitucional = correoEstudiante,
            Telefono = "0912345678", CarreraId = user.Persona.CarreraId
        });
        Assert.NotNull(estudiante);
        Assert.DoesNotContain(await repo.GetPersonasDisponiblesAsync(), x => x.Cedula == cedulaEstudiante);
        Assert.Contains(await repo.GetPersonasDisponiblesAsync(), x => x.Id == user.PersonaId);
        var perfil = await repo.CreateAsync(new() { PersonaId = user.PersonaId, TituloTercerNivel = "Ingeniería", TituloCuartoNivel = null, TipoTrabajoTitulacionId = tipo, AreasConocimientoIds = [areas[0]] });
        Assert.NotNull(perfil);
        Assert.True(await repo.ExistsAsync(perfil.Id));
        Assert.Contains(await repo.GetAllAsync(), x => x.Id == perfil.Id);
        Assert.NotNull(await repo.GetByIdAsync(perfil.Id));
        Assert.DoesNotContain(await repo.GetPersonasDisponiblesAsync(), x => x.Id == user.PersonaId);
        Assert.NotNull(await repo.UpdateAsync(perfil.Id, new() { TituloTercerNivel = "Ingeniería editada", TipoTrabajoTitulacionId = tipo, AreasConocimientoIds = [areas[1]] }));
        db.ChangeTracker.Clear();
        Assert.Equal(areas[1], (await db.PerfilesDocentesAreasConocimiento.SingleAsync(x => x.PerfilDocenteId == perfil.Id)).AreaConocimientoId);
        Assert.True(await repo.DeleteAsync(perfil.Id));
        Assert.Null(await repo.GetByIdAsync(perfil.Id));
        Assert.False((await db.Repository<PerfilUsuarioRepository>()
            .GetByUsuarioIdAsync(user.Id))!.TienePerfilDocente);
        Assert.Contains(await repo.GetPersonasDisponiblesAsync(), x => x.Id == user.PersonaId && x.TienePerfilInactivo);
        var usuarios = db.Repository<UsuariosRepository>();
        var consulta = new UsuarioQueryDto { Buscar = user.Persona.Cedula };
        Assert.True(Assert.Single((await usuarios.GetAllAsync(consulta)).Items).TienePerfilDocenteInactivo);
        var solicitud = new AGPTUG.Models.GestionUsuarios.PerfilDocente.Request.PerfilDocenteCreateRequestDto
        {
            PersonaId = user.PersonaId, TituloTercerNivel = "Ingeniería nueva",
            TipoTrabajoTitulacionId = tipo, AreasConocimientoIds = [areas[0]]
        };
        Assert.Null(await repo.CreateAsync(solicitud));
        Assert.Null(await repo.GetByIdAsync(perfil.Id));
        Assert.False(await repo.ReactivarAsync(int.MaxValue, CancellationToken.None));
        Assert.True(await repo.ReactivarAsync(user.PersonaId, CancellationToken.None));
        Assert.False(Assert.Single((await usuarios.GetAllAsync(consulta)).Items).TienePerfilDocenteInactivo);
        Assert.True(await repo.ReactivarAsync(user.PersonaId, CancellationToken.None));
        var detalle = await repo.GetByIdAsync(perfil.Id);
        Assert.Equal("Ingeniería editada", detalle!.TituloTercerNivel);
        Assert.Equal(areas[1], Assert.Single(detalle.AreasConocimientoIds));
        Assert.True((await db.Repository<PerfilUsuarioRepository>()
            .GetByUsuarioIdAsync(user.Id))!.TienePerfilDocente);
    }

    [Fact]
    public async Task PerfilDocente_ConAsignacionVigente_NoSeDesactiva()
    {
        await using var db = database.CrearContexto();
        var user = await db.UsuarioAsync();
        var propuesta = await db.PropuestaAsync();
        var tipo = await db.TiposTrabajosTitulacion.Select(x => x.Id).FirstAsync();
        var area = await db.AreasConocimiento.Select(x => x.Id).FirstAsync();
        var repo = db.Repository<PerfilDocenteRepository>();
        var perfil = await repo.CreateAsync(new()
        {
            PersonaId = user.PersonaId, TituloTercerNivel = "Ingeniería",
            TipoTrabajoTitulacionId = tipo, AreasConocimientoIds = [area]
        });
        Assert.NotNull(perfil);
        db.Asignaciones.Add(new AGPTUG.Data.Persistence.Entities.RevisionAcademica.Asignacion
        {
            PropuestaId = propuesta.Propuesta, UsuarioId = user.Id,
            EstadoAsignacionId = 2, FechaAsignacion = DateTime.UtcNow
        });
        await db.SaveChangesAsync();

        var servicio = new PerfilDocenteService(repo);
        var error = await Assert.ThrowsAsync<BusinessException>(() => servicio.DeleteAsync(perfil.Id));

        Assert.Equal(AGPTUG.Shared.Enums.ErrorCode.Conflict, error.Code);
        Assert.NotNull(await repo.GetByIdAsync(perfil.Id));
    }

    [Fact]
    public async Task PerfilUsuario_ActualizaDatosYContrasenaPersistida()
    {
        await using var db = database.CrearContexto();
        var user = await db.UsuarioAsync();
        var tipo = await db.TiposTrabajosTitulacion.Select(x => x.Id).FirstAsync();
        var area = await db.AreasConocimiento.Select(x => x.Id).FirstAsync();
        await db.Repository<PerfilDocenteRepository>().CreateAsync(new() { PersonaId = user.PersonaId, TituloTercerNivel = "Ingeniería", TipoTrabajoTitulacionId = tipo, AreasConocimientoIds = [area] });
        var repo = db.Repository<PerfilUsuarioRepository>();
        Assert.NotNull(await repo.GetByUsuarioIdAsync(user.Id));
        Assert.NotNull(await repo.GetDetailByUsuarioIdAsync(user.Id));
        Assert.True(await repo.UpdateAsync(user.Id, new() { Cedula = user.Persona.Cedula, Nombres = "María", Apellidos = "Pérez", CorreoPersonal = user.Persona.CorreoPersonal, Telefono = "0912345678", TituloTercerNivel = "Ingeniería actualizada", TipoTrabajoTitulacionId = tipo, AreasConocimientoIds = [area] }));
        Assert.Equal("María", (await repo.GetDetailByUsuarioIdAsync(user.Id))!.Nombres);
        Assert.True(await repo.UpdatePasswordAsync(user.Id, new() { ContrasenaActual = "Clave123", NuevaContrasena = "NuevaClave123", ConfirmarContrasena = "NuevaClave123" }));
        Assert.True(await db.Repository<AuthRepository>().VerifyCredentialsAsync(user.Persona.Cedula, "NuevaClave123"));
        Assert.False(await db.Repository<AuthRepository>().VerifyCredentialsAsync(user.Persona.Cedula, "Clave123"));
        Assert.Null(await repo.GetDetailByUsuarioIdAsync(int.MaxValue));
    }
}
