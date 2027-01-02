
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

    public async Task<PagedResult<UsuarioListResponseDto>> GetAllAsync(UsuarioQueryDto query)
    {
        var usuarios = _context.Usuarios.AsNoTracking();
        var buscar = query.Buscar?.Trim();
        if (!string.IsNullOrEmpty(buscar))
            usuarios = usuarios.Where(u => u.Persona.Cedula.Contains(buscar) ||
                u.Persona.Nombres.Contains(buscar) || u.Persona.Apellidos.Contains(buscar) ||
                (u.Persona.Nombres + " " + u.Persona.Apellidos).Contains(buscar) ||
                u.Persona.CorreoPersonal.Contains(buscar) ||
                (u.Persona.CorreoInstitucional != null && u.Persona.CorreoInstitucional.Contains(buscar)) ||
                u.UsuariosRoles.Any(ur => ur.Activo && ur.Rol.Nombre.Contains(buscar)));
        if (query.TienePerfilDocente.HasValue)
            usuarios = usuarios.Where(u => (u.Persona.PerfilDocente != null &&
                u.Persona.PerfilDocente.Activo) == query.TienePerfilDocente.Value);
        if (query.RolId.HasValue)
            usuarios = usuarios.Where(u => u.UsuariosRoles.Any(ur =>
                ur.Activo && ur.RolId == query.RolId.Value && ur.Rol.Activo));

        var ordenados = query.Orden == EOrderDirection.Asc
            ? usuarios.OrderBy(u => u.FechaCreacion).ThenBy(u => u.Id)
            : usuarios.OrderByDescending(u => u.FechaCreacion).ThenByDescending(u => u.Id);
        return await _persistenceService.ExecuteAsync(async () =>
        {
            var total = await usuarios.CountAsync();
            var items = await ordenados
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(u => new UsuarioListResponseDto
                {
                    Id = u.Id,
                    PersonaId = u.PersonaId,
                    PerfilDocenteId = u.Persona.PerfilDocente != null && u.Persona.PerfilDocente.Activo
                        ? u.Persona.PerfilDocente.Id : null,
                    Cedula = u.Persona.Cedula,
                    Nombres = u.Persona.Nombres,
                    Apellidos = u.Persona.Apellidos,
                    Correo = u.Persona.CorreoPersonal,
                    CorreoPersonal = u.Persona.CorreoPersonal,
                    CorreoInstitucional = u.Persona.CorreoInstitucional,
                    Activo = u.Activo,

                    TipoTrabajoTitulacion =
                        u.Persona.PerfilDocente != null && u.Persona.PerfilDocente.Activo
                            ? u.Persona.PerfilDocente
                                .TipoTrabajoTitulacion.Nombre
                            : string.Empty,

                    Roles = u.UsuariosRoles
                        .Where(ur => ur.Activo)
                        .Select(ur => ur.Rol.Nombre)
                        .ToList()
                })
                .ToListAsync();
            var personasSinPerfilActivo = items.Where(u => u.PerfilDocenteId is null)
                .Select(u => u.PersonaId)
                .ToArray();
            if (personasSinPerfilActivo.Length > 0)
            {
                var perfilesInactivos = await _context.PerfilesDocentes.IgnoreQueryFilters()
                    .Where(p => !p.Activo && personasSinPerfilActivo.Contains(p.PersonaId))
                    .Select(p => p.PersonaId)
                    .ToHashSetAsync();
                foreach (var usuario in items)
                    usuario.TienePerfilDocenteInactivo = perfilesInactivos.Contains(usuario.PersonaId);
            }

            return new PagedResult<UsuarioListResponseDto>
            {
                Items = items, Page = query.Page, PageSize = query.PageSize,
                TotalRecords = total, TotalPages = (int)Math.Ceiling((double)total / query.PageSize)
            };
        });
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
                    PersonaId = u.PersonaId,
                    FechaCreacion = u.FechaCreacion,
                    Cedula = u.Persona.Cedula,
                    Nombres = u.Persona.Nombres,
                    Apellidos = u.Persona.Apellidos,
                    Correo = u.Persona.CorreoPersonal,
                    CorreoPersonal = u.Persona.CorreoPersonal,
                    CorreoInstitucional = u.Persona.CorreoInstitucional,
                    Telefono = u.Persona.Telefono,
                    Activo = u.Activo,

                    CarreraId = u.Persona.CarreraId,
                    Carrera = u.Persona.Carrera.Nombre,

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

        PerfilDocente? perfilExistente = null;
        if (request.PerfilDocente is not null && persona is not null)
        {
            perfilExistente = await _context.PerfilesDocentes.IgnoreQueryFilters()
                .Include(p => p.AreasConocimiento)
                .FirstOrDefaultAsync(p => p.PersonaId == persona.Id);
            if (perfilExistente?.Activo == true)
                return null;
        }

        if (persona is null)
        {
            persona = new Persona { Cedula = request.Cedula, Activo = true };
        }
        persona.Nombres = request.Nombres;
        persona.Activo = true;
        persona.Apellidos = request.Apellidos;
        persona.CorreoPersonal = request.CorreoPersonal.Trim();
        if (!string.IsNullOrWhiteSpace(request.CorreoInstitucional))
            persona.CorreoInstitucional = request.CorreoInstitucional.Trim();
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

        if (request.PerfilDocente is not null)
        {
            var datosPerfil = request.PerfilDocente;
            var perfil = perfilExistente ?? new PerfilDocente { Persona = persona };
            perfil.TituloTercerNivel = datosPerfil.TituloTercerNivel.Trim();
            perfil.TituloCuartoNivel = string.IsNullOrWhiteSpace(datosPerfil.TituloCuartoNivel)
                ? null : datosPerfil.TituloCuartoNivel.Trim();
            perfil.TipoTrabajoTitulacionId = datosPerfil.TipoTrabajoTitulacionId;
            perfil.Activo = true;
            perfil.AreasConocimiento.Clear();
            foreach (var areaId in datosPerfil.AreasConocimientoIds.Distinct())
                perfil.AreasConocimiento.Add(new PerfilDocenteAreaConocimiento
                {
                    AreaConocimientoId = areaId
                });
            if (perfilExistente is null)
                _context.PerfilesDocentes.Add(perfil);
        }

        await _persistenceService.SaveChangesAsync();

        return new UsuarioResponseDto
        {
            Id = usuario.Id,
            NombreCompleto =
                $"{persona.Nombres} {persona.Apellidos}",
            Correo = persona.CorreoPersonal,
            CorreoPersonal = persona.CorreoPersonal,
            CorreoInstitucional = persona.CorreoInstitucional,
            Activo = usuario.Activo
        };
    }

    public async Task<IReadOnlyDictionary<string, string[]>> GetCreateProfileErrorsAsync(
        string cedula, UsuarioPerfilDocenteCreateRequestDto perfil)
    {
        var errors = new Dictionary<string, string[]>();
        var persona = await _context.Personas.IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Cedula == cedula);
        if (persona is not null && await _context.PerfilesDocentes.IgnoreQueryFilters()
            .AnyAsync(p => p.PersonaId == persona.Id && p.Activo))
            errors["perfilDocente"] = ["La persona ya tiene un perfil docente activo."];

        if (!await _context.TiposTrabajosTitulacion
            .AnyAsync(t => t.Id == perfil.TipoTrabajoTitulacionId))
            errors["perfilDocente.tipoTrabajoTitulacionId"] = ["El tipo de trabajo de titulación no existe."];

        var areasIds = perfil.AreasConocimientoIds?.Distinct().ToList() ?? [];
        var validas = await _context.AreasConocimiento
            .CountAsync(a => areasIds.Contains(a.Id));
        if (validas != areasIds.Count)
            errors["perfilDocente.areasConocimientoIds"] = ["Una o más áreas de conocimiento no existen."];

        return errors;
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
        if (persona.Estudiante is null || !string.IsNullOrWhiteSpace(request.CorreoInstitucional))
            persona.CorreoInstitucional = string.IsNullOrWhiteSpace(request.CorreoInstitucional)
                ? null : request.CorreoInstitucional.Trim();
        persona.Telefono = request.Telefono;

        // Carrera
        persona.CarreraId = request.CarreraId;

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
            CorreoInstitucional = persona.CorreoInstitucional,
            Activo = usuario.Activo
        };
    }

    public async Task<bool> TienePerfilDocenteActivoAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.Usuarios.AsNoTracking().AnyAsync(u =>
                u.Id == id && u.Persona.PerfilDocente != null &&
                u.Persona.PerfilDocente.Activo));
    }

    public async Task<bool> TieneAsignacionesActivasAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.Asignaciones.AsNoTracking().AnyAsync(a =>
                a.UsuarioId == id && a.FechaFinalizacion == null));
    }

    public async Task<bool> TieneRevisionesPendientesAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.Revisiones.AsNoTracking().AnyAsync(r =>
                r.Asignacion.UsuarioId == id && !r.EstadoRevision.EsFinal &&
                !_context.Revisiones.Any(posterior =>
                    posterior.AsignacionId == r.AsignacionId &&
                    posterior.VersionPropuestaId == r.VersionPropuestaId &&
                    (posterior.FechaRevision > r.FechaRevision ||
                     (posterior.FechaRevision == r.FechaRevision && posterior.Id > r.Id)))));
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

    public async Task<bool> ExistsByCorreoPersonalEnOtraPersonaAsync(string correoPersonal, string cedula)
    {
        return await _persistenceService.ExecuteAsync(() =>
            _context.Personas.IgnoreQueryFilters()
                .AnyAsync(p => p.Cedula != cedula && p.CorreoPersonal == correoPersonal));
    }

    public async Task<bool> ExistsByCorreoInstitucionalEnOtraPersonaAsync(string correoInstitucional, string cedula)
    {
        return await _persistenceService.ExecuteAsync(() =>
            _context.Personas.IgnoreQueryFilters()
                .AnyAsync(p => p.Cedula != cedula && p.CorreoInstitucional == correoInstitucional));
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
