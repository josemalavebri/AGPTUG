using AGPTUG.Data.Persistence.Entities.Usuarios;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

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
                .Include(u => u.Persona)
                .FirstOrDefaultAsync(u =>
                    u.Persona.CorreoInstitucional == correo &&
                    u.Activo &&
                    u.Persona.Activo);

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
                .Where(u =>
                    u.Persona.CorreoInstitucional == correo &&
                    u.Activo &&
                    u.Persona.Activo)
                .Select(u => new AuthUserResponseDto
                {
                    IdUsuario = u.Id,
                    Nombres = u.Persona.Nombres,
                    Apellidos = u.Persona.Apellidos,
                    Correo = u.Persona.CorreoInstitucional,

                    Roles = u.UsuariosRoles
                        .Where(ur => ur.Activo)
                        .Select(ur => ur.Rol.Nombre)
                        .Distinct()
                        .ToList()
                })
                .FirstOrDefaultAsync();
        });
    }
}