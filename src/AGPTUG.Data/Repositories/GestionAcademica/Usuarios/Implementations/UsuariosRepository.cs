namespace AGPTUG.Data.Repositories.GestionAcademica.Usuarios.Implementations;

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
                    Correo = u.Persona.Correo,
                    Activo = u.Activo,
                    TipoTrabajoTitulacion =
                        u.Persona.TipoTrabajoTitulacion.Nombre,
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
                    Correo = u.Persona.Correo,
                    Telefono = u.Persona.Telefono,
                    Activo = u.Activo,
                    TipoTrabajoTitulacionId =
                        u.Persona.TipoTrabajoTitulacionId.HasValue
                            ? u.Persona.TipoTrabajoTitulacionId.Value
                            : 0,
                    TipoTrabajoTitulacion =
                        u.Persona.TipoTrabajoTitulacion.Nombre,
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
        var persona = new Persona
        {
            Cedula = request.Cedula,
            Nombres = request.Nombres,
            Apellidos = request.Apellidos,
            Correo = request.Correo,
            Telefono = request.Telefono,
            TipoTrabajoTitulacionId =
                request.TipoTrabajoTitulacionId,
            Activo = true
        };

        var usuario = new Usuario
        {
            Persona = persona,
            Activo = true,
            FechaCreacion = DateTime.UtcNow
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
                FechaAsignacion = DateTime.UtcNow
            });
        }

        _context.Usuarios.Add(usuario);

        await _persistenceService.SaveChangesAsync();

        return new UsuarioResponseDto
        {
            Id = usuario.Id,
            NombreCompleto =
                $"{persona.Nombres} {persona.Apellidos}",
            Correo = persona.Correo,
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

        usuario.Persona.Nombres = request.Nombres;
        usuario.Persona.Apellidos = request.Apellidos;
        usuario.Persona.Correo = request.Correo;
        usuario.Persona.Telefono = request.Telefono;
        usuario.Persona.TipoTrabajoTitulacionId =
            request.TipoTrabajoTitulacionId;

        usuario.Activo = request.Activo;
        usuario.Persona.Activo = request.Activo;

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
                usuarioRol.FechaAsignacion = DateTime.UtcNow;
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
                FechaAsignacion = DateTime.UtcNow
            });
        }

        await _persistenceService.SaveChangesAsync();

        return new UsuarioResponseDto
        {
            Id = usuario.Id,
            NombreCompleto =
                $"{usuario.Persona.Nombres} {usuario.Persona.Apellidos}",
            Correo = usuario.Persona.Correo,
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
}