namespace AGPTUG.Data.Repositories.Implementations;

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
        string correo,
        string password)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            var usuario = await _context.Usuarios
                .AsNoTracking()
                .FirstOrDefaultAsync(usuario =>
                    usuario.Correo == correo &&
                    usuario.Activo);

            if (usuario is null)
                return false;

            var resultado = _passwordHasher.VerifyHashedPassword(
                usuario,
                usuario.ContrasenaHash,
                password
            );

            return resultado != PasswordVerificationResult.Failed;
        });
    }

    public async Task<AuthUserResponseDto?> GetAuthUserByCorreoAsync(
        string correo)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Usuarios
                .AsNoTracking()
                .Where(usuario =>
                    usuario.Correo == correo &&
                    usuario.Activo)
                .Select(usuario => new AuthUserResponseDto
                {
                    IdUsuario = usuario.Id,
                    Nombres = usuario.Nombres,
                    Apellidos = usuario.Apellidos,
                    Correo = usuario.Correo,

                    Roles = usuario.Roles
                        .Where(ur => ur.Activo)
                        .Select(ur => ur.Rol.Nombre)
                        .Distinct()
                        .ToList()
                })
                .FirstOrDefaultAsync();
        });
    }
}