namespace AGPTUG.Data.Repositories.Implementations;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public UsuarioRepository(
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
        {
            return await _context.Usuarios
                .AsNoTracking()
                .Select(usuario => new UsuarioListResponseDto
                {
                    Id = usuario.Id,
                    Nombres = usuario.Nombres,
                    Apellidos = usuario.Apellidos,
                    Cedula = usuario.Cedula,
                    Correo = usuario.Correo,
                    Activo = usuario.Activo,

                    Roles = usuario.Roles
                        .Select(ur => new UsuarioRolResponseDto
                        {
                            RolId = ur.RolId,
                            Nombre = ur.Rol.Nombre,
                            Activo = ur.Activo,
                            FechaAsignacion = ur.FechaAsignacion
                        })
                        .ToList()
                })
                .ToListAsync();
        });
    }

    public async Task<UsuarioByIdResponseDto?> GetByIdAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Usuarios
                .AsNoTracking()
                .Where(usuario => usuario.Id == id)
                .Select(usuario => new UsuarioByIdResponseDto
                {
                    Id = usuario.Id,
                    Nombres = usuario.Nombres,
                    Apellidos = usuario.Apellidos,
                    Cedula = usuario.Cedula,
                    Correo = usuario.Correo,
                    Telefono = usuario.Telefono,
                    Activo = usuario.Activo,
                    FechaCreacion = usuario.FechaCreacion,

                    Roles = usuario.Roles
                        .Select(ur => new UsuarioRolResponseDto
                        {
                            RolId = ur.RolId,
                            Nombre = ur.Rol.Nombre,
                            Activo = ur.Activo,
                            FechaAsignacion = ur.FechaAsignacion
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();
        });
    }

    public async Task<UsuarioResponseDto> CreateAsync(
        UsuarioCreateRequestDto request)
    {
        var idsRoles = request.IdsRoles.Distinct().ToList();

        var roles = await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Roles
                .Where(rol => idsRoles.Contains(rol.Id))
                .ToListAsync();
        });

        if (roles.Count != idsRoles.Count)
        {
            throw new PersistenceException(
                ErrorCode.PersistenceWrite,
                PersistenceMessages.ERROR_GUARDAR
            );
        }

        var usuario = new Usuario
        {
            Nombres = request.Nombres,
            Apellidos = request.Apellidos,
            Cedula = request.Cedula,
            Correo = request.Correo,
            Telefono = request.Telefono,
            Activo = true,
            LineaId = 1
        };

        usuario.ContrasenaHash = _passwordHasher.HashPassword(
            usuario,
            request.Contrasena
        );

        var fechaAsignacion = DateTime.UtcNow;

        foreach (var rol in roles)
        {
            usuario.Roles.Add(new UsuarioRol
            {
                RolId = rol.Id,
                Activo = true,
                FechaAsignacion = fechaAsignacion
            });
        }

        _context.Usuarios.Add(usuario);

        await _persistenceService.SaveChangesAsync();

        return new UsuarioResponseDto
        {
            Id = usuario.Id,
            Nombres = usuario.Nombres,
            Apellidos = usuario.Apellidos,
            Correo = usuario.Correo,
            Activo = usuario.Activo
        };
    }

    public async Task<bool> UpdateAsync(
        int id,
        UsuarioUpdateRequestDto request)
    {
        var usuario = await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Usuarios
                .FirstOrDefaultAsync(usuario => usuario.Id == id);
        });

        if (usuario is null)
            return false;

        var idsRoles = request.IdsRoles.Distinct().ToList();

        var roles = await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Roles
                .Where(rol => idsRoles.Contains(rol.Id))
                .ToListAsync();
        });

        if (roles.Count != idsRoles.Count)
        {
            throw new PersistenceException(
                ErrorCode.PersistenceWrite,
                PersistenceMessages.ERROR_GUARDAR
            );
        }

        usuario.Nombres = request.Nombres;
        usuario.Apellidos = request.Apellidos;
        usuario.Cedula = request.Cedula;
        usuario.Correo = request.Correo;
        usuario.Telefono = request.Telefono;

        var asignacionesActuales = await _persistenceService.ExecuteAsync(
            async () =>
            {
                return await _context.UsuariosRoles
                    .Where(ur => ur.UsuarioId == id)
                    .ToListAsync();
            });

        var fechaActual = DateTime.UtcNow;

        // Actualizar las asignaciones existentes.
        foreach (var asignacion in asignacionesActuales)
        {
            var debeEstarAsignado = idsRoles.Contains(asignacion.RolId);

            if (debeEstarAsignado && !asignacion.Activo)
            {
                asignacion.Activo = true;
                asignacion.FechaAsignacion = fechaActual;
            }
            else if (!debeEstarAsignado && asignacion.Activo)
            {
                asignacion.Activo = false;
            }
        }

        // Identificar los roles que nunca fueron asignados.
        var idsRolesExistentes = asignacionesActuales
            .Select(ur => ur.RolId)
            .ToHashSet();

        var nuevasAsignaciones = roles
            .Where(rol => !idsRolesExistentes.Contains(rol.Id))
            .Select(rol => new UsuarioRol
            {
                UsuarioId = id,
                RolId = rol.Id,
                Activo = true,
                FechaAsignacion = fechaActual
            });

        _context.UsuariosRoles.AddRange(nuevasAsignaciones);

        await _persistenceService.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var usuario = await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Usuarios
                .FirstOrDefaultAsync(usuario => usuario.Id == id);
        });

        if (usuario is null)
            return false;

        usuario.Activo = false;

        var asignaciones = await _persistenceService.ExecuteAsync(
            async () =>
            {
                return await _context.UsuariosRoles
                    .Where(ur => ur.UsuarioId == id && ur.Activo)
                    .ToListAsync();
            });

        foreach (var asignacion in asignaciones)
        {
            asignacion.Activo = false;
        }

        await _persistenceService.SaveChangesAsync();

        return true;
    }
}
