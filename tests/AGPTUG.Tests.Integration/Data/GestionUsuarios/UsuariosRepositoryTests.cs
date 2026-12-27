using AGPTUG.Data.Repositories.Auth.Implementations;
using AGPTUG.Data.Repositories.GestionUsuarios.Implementations;
using AGPTUG.Tests.Integration.Data.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace AGPTUG.Tests.Integration.Data.GestionUsuarios;

[Collection("SqlServer"), Trait("Category", "Persistence")]
public sealed class UsuariosRepositoryTests(SqlServerFixture database)
{
    [Fact]
    public async Task Usuarios_CreaHashYRolesActualizaYDesactivaPersona()
    {
        await using var db = database.CrearContexto();
        var user = await db.UsuarioAsync();
        var repo = db.Repository<UsuariosRepository>();
        Assert.NotEqual("Clave123", user.ContrasenaHash);
        Assert.True(await repo.ExistsAsync(user.Id));
        Assert.Contains(await repo.GetAllAsync(), x => x.Id == user.Id);
        Assert.Single((await repo.GetByIdAsync(user.Id))!.Roles);
        Assert.NotNull(await repo.UpdateAsync(user.Id, new() { Nombres = "María", Apellidos = "Pérez", CorreoPersonal = user.Persona.CorreoPersonal, Telefono = user.Persona.Telefono, CarreraId = user.Persona.CarreraId, RolesIds = [1, 2], Activo = true }));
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
