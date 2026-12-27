
namespace AGPTUG.Data.Repositories.GestionUsuarios.Implementations;

public class UsuariosRepository : IUsuariosRepository
{
    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public UsuariosRepository(
        AGPTUGDbContext context,
        IPersistenceService persistenceService,
        IPasswordHasher<Usuario> passwordHasher)
    {
        _context = context;
        _persistenceService = persistenceService;
        _passwordHasher = passwordHasher;
    }

    public async Task<List<UsuarioListResponseDto>> GetAllAsync()
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.Usuarios
                .AsNoTracking()
                .Select(u => new UsuarioListResponseDto
                {
                    Id = u.Id,
                    Cedula = u.Persona.Cedula,
                    Nombres = u.Persona.Nombres,
                    Apellidos = u.Persona.Apellidos,
                    Correo = u.Persona.CorreoPersonal,
                    Activo = u.Activo,

                    TipoTrabajoTitulacion =
                        u.Persona.PerfilDocente != null
                            ? u.Persona.PerfilDocente
                                .TipoTrabajoTitulacion.Nombre
                            : string.Empty,

                    Roles = u.UsuariosRoles
                        .Where(ur => ur.Activo)
                        .Select(ur => ur.Rol.Nombre)
                        .ToList()
                })
                .ToListAsync());
    }

    public async Task<UsuarioDetailResponseDto?> GetByIdAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.Usuarios
                .AsNoTracking()
                .Where(u => u.Id == id)
                .Select(u => new UsuarioDetailResponseDto
                {
                    Id = u.Id,
                    Cedula = u.Persona.Cedula,
                    Nombres = u.Persona.Nombres,
                    Apellidos = u.Persona.Apellidos,
                    Correo = u.Persona.CorreoPersonal,
                    Telefono = u.Persona.Telefono,
                    Activo = u.Activo,

                    CarreraId = u.Persona.CarreraId,

                    TipoTrabajoTitulacionId =
                        u.Persona.PerfilDocente != null
                            ? u.Persona.PerfilDocente.TipoTrabajoTitulacionId
                            : 0,

                    TipoTrabajoTitulacion =
                        u.Persona.PerfilDocente != null
                            ? u.Persona.PerfilDocente.TipoTrabajoTitulacion.Nombre
                            : string.Empty,

                    Roles = u.UsuariosRoles
                        .Where(ur => ur.Activo)
                        .Select(ur => new UsuarioRolResponseDto
                        {
                            Id = ur.RolId,
                            Nombre = ur.Rol.Nombre
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync());
    }


    public async Task<UsuarioResponseDto?> CreateAsync(
      UsuarioCreateRequestDto request)
    {
        var ahora = DateTime.UtcNow;

        var persona = new Persona
        {
            Cedula = request.Cedula,
            Nombres = request.Nombres,
            Apellidos = request.Apellidos,
            CorreoPersonal = request.Correo,
            Telefono = request.Telefono,
            CarreraId = request.CarreraId,
            Activo = true
        };

        var usuario = new Usuario
        {
            Persona = persona,
            Activo = true,
            FechaCreacion = ahora
        };

        usuario.ContrasenaHash = _passwordHasher.HashPassword(
            usuario,
            request.Password);

        foreach (var rolId in request.RolesIds.Distinct())
        {
            usuario.UsuariosRoles.Add(new UsuarioRol
            {
                RolId = rolId,
                Activo = true,
                FechaAsignacion = ahora
            });
        }

        _context.Usuarios.Add(usuario);

        await _persistenceService.SaveChangesAsync();

        return new UsuarioResponseDto
        {
            Id = usuario.Id,
            NombreCompleto =
                $"{persona.Nombres} {persona.Apellidos}",
            Correo = persona.CorreoPersonal,
            Activo = usuario.Activo
        };
    }
    public async Task<UsuarioResponseDto?> UpdateAsync(
        int id,
        UsuarioUpdateRequestDto request)
    {
        var usuario = await _context.Usuarios
            .Include(u => u.Persona)
            .Include(u => u.UsuariosRoles)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (usuario is null)
            return null;

        var ahora = DateTime.UtcNow;
        var persona = usuario.Persona;

        // Datos personales
        persona.Nombres = request.Nombres;
        persona.Apellidos = request.Apellidos;
        persona.CorreoPersonal = request.Correo;
        persona.Telefono = request.Telefono;

        // Carrera
        persona.CarreraId = request.CarreraId;

        // Estado de la cuenta
        usuario.Activo = request.Activo;
        persona.Activo = request.Activo;

        // Roles solicitados
        var rolesSolicitados = request.RolesIds
            .Distinct()
            .ToHashSet();

        foreach (var usuarioRol in usuario.UsuariosRoles)
        {
            var debeEstarActivo =
                rolesSolicitados.Contains(usuarioRol.RolId);

            if (usuarioRol.Activo && !debeEstarActivo)
                usuarioRol.Activo = false;

            if (!usuarioRol.Activo && debeEstarActivo)
            {
                usuarioRol.Activo = true;
                usuarioRol.FechaAsignacion = ahora;
            }
        }

        var rolesExistentes = usuario.UsuariosRoles
            .Select(ur => ur.RolId)
            .ToHashSet();

        foreach (var rolId in rolesSolicitados.Except(rolesExistentes))
        {
            usuario.UsuariosRoles.Add(new UsuarioRol
            {
                UsuarioId = usuario.Id,
                RolId = rolId,
                Activo = true,
                FechaAsignacion = ahora
            });
        }

        await _persistenceService.SaveChangesAsync();

        return new UsuarioResponseDto
        {
            Id = usuario.Id,
            NombreCompleto =
                $"{persona.Nombres} {persona.Apellidos}",
            Correo = persona.CorreoPersonal,
            Activo = usuario.Activo
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var usuario = await _context.Usuarios
            .Include(u => u.Persona)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (usuario is null || !usuario.Activo)
            return false;

        usuario.Activo = false;
        usuario.Persona.Activo = false;

        await _persistenceService.SaveChangesAsync();

        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(
            () => _context.Usuarios.AnyAsync(u => u.Id == id));
    }

    public async Task<bool> ExistsActiveReviewerAsync(int id)
    {
        const int rolRevisorId = 1;

        return await _persistenceService.ExecuteAsync(
            () => _context.Usuarios.AnyAsync(u =>
                u.Id == id && u.Activo &&
                u.UsuariosRoles.Any(ur =>
                    ur.RolId == rolRevisorId && ur.Activo)));
    }
}
