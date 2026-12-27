using System.Data.SqlTypes;
using AGPTUG.Data.Persistence.Entities.GestionUsuarios;
using AGPTUG.Data.Persistence.Entities.GestionAcademica;
using AGPTUG.Data.Repositories.Auth.Implementations;
using AGPTUG.Data.Repositories.GestionUsuarios.Implementations;
using AGPTUG.Tests.Integration.Data.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace AGPTUG.Tests.Integration.Data.Auth;

[Collection("SqlServer"), Trait("Category", "Persistence")]
public sealed class AuthRepositoryTests(SqlServerFixture database)
{
    [Fact]
    public async Task Login_CuandoPersonaEsEstudiante_RechazaCuentaPreexistente()
    {
        await using var db = database.CrearContexto();
        var usuario = await db.UsuarioAsync();
        db.Estudiantes.Add(new Estudiante
        {
            PersonaId = usuario.PersonaId,
            Activo = true
        });
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        var repo = db.Repository<AuthRepository>();
        Assert.False(await repo.VerifyCredentialsAsync(usuario.Persona.Cedula, "Clave123"));
        Assert.Null(await repo.GetAuthUserByIdentificadorAsync(usuario.Persona.Cedula));
    }

    [Fact]
    public async Task Login_CuandoCredencialesSonValidas_BuscaPorCorreoYCedulaSinCargarPerfilDocente()
    {
        await using var db = database.CrearContexto();
        var usuario = await db.UsuarioAsync();
        var persona = usuario.Persona;
        db.ChangeTracker.Clear();
        var repo = db.Repository<AuthRepository>();

        Assert.True(await repo.VerifyCredentialsAsync(persona.CorreoPersonal, "Clave123"));
        Assert.True(await repo.VerifyCredentialsAsync(persona.Cedula, "Clave123"));

        foreach (var identificador in new[] { persona.CorreoPersonal, persona.Cedula })
        {
            var autenticado = await repo.GetAuthUserByIdentificadorAsync(identificador);
            Assert.NotNull(autenticado);
            Assert.Equal(usuario.Id, autenticado.UsuarioId);
            Assert.Equal(persona.Cedula, autenticado.Cedula);
            Assert.Equal(persona.Nombres, autenticado.Nombres);
            Assert.Equal(persona.Apellidos, autenticado.Apellidos);
            Assert.Equal(persona.CorreoPersonal, autenticado.Correo);
            Assert.Single(autenticado.Roles);
        }

        Assert.Empty(db.ChangeTracker.Entries());
    }

    [Fact]
    public async Task Login_CuandoCredencialesSonIncorrectasOUsuarioNoExiste_RechazaAcceso()
    {
        await using var db = database.CrearContexto();
        var usuario = await db.UsuarioAsync();
        var repo = db.Repository<AuthRepository>();

        Assert.False(await repo.VerifyCredentialsAsync(usuario.Persona.CorreoPersonal, "Incorrecta123"));
        Assert.False(await repo.VerifyCredentialsAsync("ausente@example.test", "Clave123"));
        Assert.Null(await repo.GetAuthUserByIdentificadorAsync("ausente@example.test"));

        await db.Repository<UsuariosRepository>().DeleteAsync(usuario.Id);
        Assert.False(await repo.VerifyCredentialsAsync(usuario.Persona.Cedula, "Clave123"));
        Assert.Null(await repo.GetAuthUserByIdentificadorAsync(usuario.Persona.Cedula));
    }

    [Fact]
    public async Task GetAuthUser_CuandoHayRolesOAsignacionesInactivos_DevuelveSoloRolesVigentes()
    {
        await using var db = database.CrearContexto();
        var usuario = await db.UsuarioAsync();
        var rolesEsperados = await db.UsuariosRoles
            .Where(ur => ur.UsuarioId == usuario.Id)
            .Select(ur => ur.Rol.Nombre)
            .ToListAsync();
        var rolActivo = new Rol { Nombre = RepositoryScenario.Nombre() };
        var rolInactivo = new Rol { Nombre = RepositoryScenario.Nombre(), Activo = false };
        var rolSinAsignacionActiva = new Rol { Nombre = RepositoryScenario.Nombre() };
        db.UsuariosRoles.AddRange(
            new UsuarioRol { UsuarioId = usuario.Id, Rol = rolActivo, Activo = true, FechaAsignacion = DateTime.UtcNow },
            new UsuarioRol { UsuarioId = usuario.Id, Rol = rolInactivo, Activo = true, FechaAsignacion = DateTime.UtcNow },
            new UsuarioRol { UsuarioId = usuario.Id, Rol = rolSinAsignacionActiva, Activo = false, FechaAsignacion = DateTime.UtcNow });
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        rolesEsperados.Add(rolActivo.Nombre);

        var autenticado = await db.Repository<AuthRepository>()
            .GetAuthUserByIdentificadorAsync(usuario.Persona.CorreoPersonal);

        Assert.NotNull(autenticado);
        Assert.Equal(rolesEsperados.OrderBy(nombre => nombre), autenticado.Roles.OrderBy(nombre => nombre));
        Assert.Empty(db.ChangeTracker.Entries());
    }

    [Fact]
    public async Task Login_CuandoPersonaHistoricaNoTieneCarrera_VerificaCredencialesYObtieneUsuario()
    {
        await using var db = database.CrearContexto();
        await using var transaction = await db.Database.BeginTransactionAsync();
        var usuario = await db.UsuarioAsync();
        var correo = usuario.Persona.CorreoPersonal;
        var cedula = usuario.Persona.Cedula;

        // Reproduce el esquema anterior a AlineacionValidacionesFrontBackend.
        // La transacción revierte tanto el esquema como los datos de prueba.
        await db.Database.ExecuteSqlRawAsync("ALTER TABLE [Personas] ALTER COLUMN [CarreraId] int NULL;");
        await db.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE [Personas] SET [CarreraId] = NULL WHERE [Id] = {usuario.PersonaId}");
        db.ChangeTracker.Clear();

        // La consulta anterior materializaba Persona y fallaba al leer CarreraId.
        await Assert.ThrowsAsync<SqlNullValueException>(() => db.Usuarios
            .AsNoTracking()
            .Include(u => u.Persona)
            .SingleAsync(u => u.Id == usuario.Id));

        var repo = db.Repository<AuthRepository>();
        Assert.True(await repo.VerifyCredentialsAsync(correo, "Clave123"));
        Assert.True(await repo.VerifyCredentialsAsync(cedula, "Clave123"));
        Assert.False(await repo.VerifyCredentialsAsync(correo, "Incorrecta123"));
        Assert.False(await repo.VerifyCredentialsAsync("ausente@example.test", "Clave123"));

        var autenticado = await repo.GetAuthUserByIdentificadorAsync(correo);
        Assert.NotNull(autenticado);
        Assert.Equal(usuario.Id, autenticado.UsuarioId);
        Assert.Equal(correo, autenticado.Correo);
        Assert.NotEmpty(autenticado.Roles);
        Assert.Empty(db.ChangeTracker.Entries());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Login_CuandoUsuarioOPersonaEstanInactivos_RechazaAcceso(bool desactivarPersona)
    {
        await using var db = database.CrearContexto();
        var usuario = await db.UsuarioAsync();
        var correo = usuario.Persona.CorreoPersonal;
        if (desactivarPersona)
            usuario.Persona.Activo = false;
        else
            usuario.Activo = false;
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        var repo = db.Repository<AuthRepository>();
        Assert.False(await repo.VerifyCredentialsAsync(correo, "Clave123"));
        Assert.Null(await repo.GetAuthUserByIdentificadorAsync(correo));
    }
}
