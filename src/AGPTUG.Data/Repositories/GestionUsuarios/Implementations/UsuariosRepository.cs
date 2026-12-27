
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
                    PersonaId = u.PersonaId,
                    PerfilDocenteId = u.Persona.PerfilDocente != null
                        ? u.Persona.PerfilDocente.Id : null,
                    Cedula = u.Persona.Cedula,
                    Nombres = u.Persona.Nombres,
                    Apellidos = u.Persona.Apellidos,
                    Correo = u.Persona.CorreoPersonal,
                    CorreoPersonal = u.Persona.CorreoPersonal,
                    CorreoEstudiantil = u.Persona.CorreoEstudiantil,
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
                    CorreoPersonal = u.Persona.CorreoPersonal,
                    CorreoEstudiantil = u.Persona.CorreoEstudiantil,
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

        var persona = await _context.Personas.IgnoreQueryFilters()
            .Include(p => p.Estudiante)
            .FirstOrDefaultAsync(p => p.Cedula == request.Cedula);
        if (persona is null)
        {
            persona = new Persona { Cedula = request.Cedula, Activo = true };
        }
        persona.Nombres = request.Nombres;
        persona.Activo = true;
        persona.Apellidos = request.Apellidos;
        persona.CorreoPersonal = request.CorreoPersonal.Trim();
        if (!string.IsNullOrWhiteSpace(request.CorreoEstudiantil))
            persona.CorreoEstudiantil = request.CorreoEstudiantil.Trim();
        persona.Telefono = request.Telefono;
        persona.CarreraId = request.CarreraId;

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
            CorreoPersonal = persona.CorreoPersonal,
            CorreoEstudiantil = persona.CorreoEstudiantil,
            Activo = usuario.Activo
        };
    }
    public async Task<UsuarioResponseDto?> UpdateAsync(
        int id,
        UsuarioUpdateRequestDto request)
    {
        var usuario = await _context.Usuarios
            .Include(u => u.Persona)
                .ThenInclude(p => p.Estudiante)
            .Include(u => u.UsuariosRoles)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (usuario is null)
            return null;

        var ahora = DateTime.UtcNow;
        var persona = usuario.Persona;

        // Datos personales
        persona.Nombres = request.Nombres;
        persona.Apellidos = request.Apellidos;
        persona.CorreoPersonal = request.CorreoPersonal.Trim();
        if (persona.Estudiante is null || !string.IsNullOrWhiteSpace(request.CorreoEstudiantil))
            persona.CorreoEstudiantil = string.IsNullOrWhiteSpace(request.CorreoEstudiantil)
                ? null : request.CorreoEstudiantil.Trim();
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
            CorreoPersonal = persona.CorreoPersonal,
            CorreoEstudiantil = persona.CorreoEstudiantil,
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

    public async Task<bool> ExistsByCedulaAsync(string cedula)
    {
        return await _persistenceService.ExecuteAsync(
            () => _context.Usuarios.IgnoreQueryFilters()
                .AnyAsync(u => u.Persona.Cedula == cedula));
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
