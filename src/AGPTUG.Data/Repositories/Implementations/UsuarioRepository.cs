using AGPTUG.Data.Persistence.Entities.Personas;
using AGPTUG.Data.Persistence.Entities.Usuarios;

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
                    Nombres = usuario.Persona.Nombres,
                    Apellidos = usuario.Persona.Apellidos,
                    Cedula = usuario.Persona.Cedula,
                    Correo = usuario.Persona.CorreoInstitucional,
                    Activo = usuario.Activo,

                    Roles = usuario.UsuariosRoles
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
                    Nombres = usuario.Persona.Nombres,
                    Apellidos = usuario.Persona.Apellidos,
                    Cedula = usuario.Persona.Cedula,
                    Correo = usuario.Persona.CorreoInstitucional,
                    Telefono = usuario.Persona.Telefono,
                    Activo = usuario.Activo,
                    FechaCreacion = usuario.FechaCreacion,

                    Roles = usuario.UsuariosRoles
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
        var fechaAsignacion = DateTime.UtcNow;

        var usuario = new Usuario
        {
            Activo = true,

            Persona = new Persona
            {
                Nombres = request.Nombres,
                Apellidos = request.Apellidos,
                Cedula = request.Cedula,
                CorreoInstitucional = request.Correo,
                Telefono = request.Telefono,
                Activo = true,
                TipoTrabajoTitulacionId = request.TipoTrabajoTitulacionId
            }
        };

        usuario.ContrasenaHash = _passwordHasher.HashPassword(
            usuario,
            request.Contrasena
        );

        usuario.UsuariosRoles = request.IdsRoles
            .Distinct()
            .Select(rolId => new UsuarioRol
            {
                RolId = rolId,
                Activo = true,
                FechaAsignacion = fechaAsignacion
            })
            .ToList();

        _context.Usuarios.Add(usuario);

        await _persistenceService.SaveChangesAsync();

        return new UsuarioResponseDto
        {
            Id = usuario.Id,
            Nombres = usuario.Persona.Nombres,
            Apellidos = usuario.Persona.Apellidos,
            Correo = usuario.Persona.CorreoInstitucional,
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
                .Include(u => u.Persona)
                .FirstOrDefaultAsync(u => u.Id == id);
        });

        if (usuario is null)
            return false;

        usuario.Persona.Nombres = request.Nombres;
        usuario.Persona.Apellidos = request.Apellidos;
        usuario.Persona.Cedula = request.Cedula;
        usuario.Persona.CorreoInstitucional = request.Correo;
        usuario.Persona.Telefono = request.Telefono;

        usuario.Persona.TipoTrabajoTitulacionId =
            request.TipoTrabajoTitulacionId;

        var idsRoles = request.IdsRoles
            .Distinct()
            .ToHashSet();

        var asignacionesActuales = await _persistenceService.ExecuteAsync(
            async () =>
            {
                return await _context.UsuariosRoles
                    .Where(ur => ur.UsuarioId == id)
                    .ToListAsync();
            });

        var fechaActual = DateTime.UtcNow;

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

        var idsRolesExistentes = asignacionesActuales
            .Select(ur => ur.RolId)
            .ToHashSet();

        var nuevasAsignaciones = idsRoles
            .Where(rolId => !idsRolesExistentes.Contains(rolId))
            .Select(rolId => new UsuarioRol
            {
                UsuarioId = id,
                RolId = rolId,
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
                .FirstOrDefaultAsync(u => u.Id == id);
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