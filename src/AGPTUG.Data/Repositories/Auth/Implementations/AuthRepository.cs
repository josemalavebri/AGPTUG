namespace AGPTUG.Data.Repositories.Auth.Implementations;

public class AuthRepository : IAuthRepository
{
    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public AuthRepository(
        AGPTUGDbContext context,
        IPersistenceService persistenceService,
        IPasswordHasher<Usuario> passwordHasher)
    {
        _context = context;
        _persistenceService = persistenceService;
        _passwordHasher = passwordHasher;
    }

    public async Task<bool> VerifyCredentialsAsync(
        string identificador,
        string password)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            if (await _context.Estudiantes.IgnoreQueryFilters().AnyAsync(e =>
                e.Persona.Usuario != null &&
                (e.Persona.Cedula == identificador ||
                 e.Persona.CorreoPersonal == identificador)))
                return false;

            // Persona solo interviene en el filtro; sus datos académicos no son necesarios para autenticar.
            var usuario = await _context.Usuarios
                .AsNoTracking()
                .FirstOrDefaultAsync(u =>
                    u.Activo &&
                    u.Persona.Activo &&
                    (u.Persona.Cedula == identificador ||
                     u.Persona.CorreoPersonal == identificador));

            if (usuario is null)
                return false;

            var result = _passwordHasher.VerifyHashedPassword(
                usuario,
                usuario.ContrasenaHash,
                password);

            return result != PasswordVerificationResult.Failed;
        });
    }

    public async Task<AuthUserResponseDto?> GetAuthUserByIdentificadorAsync(
        string identificador)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            if (await _context.Estudiantes.IgnoreQueryFilters().AnyAsync(e =>
                e.Persona.Usuario != null &&
                (e.Persona.Cedula == identificador ||
                 e.Persona.CorreoPersonal == identificador)))
                return null;

            return await _context.Usuarios
                .AsNoTracking()
                .Where(u =>
                    u.Activo &&
                    u.Persona.Activo &&
                    (u.Persona.Cedula == identificador ||
                     u.Persona.CorreoPersonal == identificador))
                .Select(u => new AuthUserResponseDto
                {
                    UsuarioId = u.Id,
                    Cedula = u.Persona.Cedula,
                    Nombres = u.Persona.Nombres,
                    Apellidos = u.Persona.Apellidos,
                    Correo = u.Persona.CorreoPersonal,
                    Roles = u.UsuariosRoles
                        .Where(ur => ur.Activo)
                        .Select(ur => ur.Rol.Nombre)
                        .ToList()
                })
                .FirstOrDefaultAsync();
        });
    }
}
