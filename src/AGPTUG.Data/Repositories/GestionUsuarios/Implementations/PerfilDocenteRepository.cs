namespace AGPTUG.Data.Repositories.GestionUsuarios.Implementations;

public class PerfilDocenteRepository : IPerfilDocenteRepository
{
    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;

    public PerfilDocenteRepository(
        AGPTUGDbContext context,
        IPersistenceService persistenceService)
    {
        _context = context;
        _persistenceService = persistenceService;
    }

    public async Task<List<TipoTrabajoTitulacionOptionDto>> GetTiposTrabajoTitulacionAsync()
    {
        return await _context.TiposTrabajosTitulacion
            .AsNoTracking()
            .OrderBy(tipo => tipo.Nombre)
            .Select(tipo => new TipoTrabajoTitulacionOptionDto
            {
                Id = tipo.Id,
                Nombre = tipo.Nombre
            })
            .ToListAsync();
    }

    public async Task<List<PerfilDocenteListResponseDto>> GetAllAsync(OrderQueryDto? query = null)
    {
        var orden = query?.Orden ?? EOrderDirection.Desc;
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.PerfilesDocentes
                .AsNoTracking()
                .OrderByDirection(orden, p => p.Id)
                .Select(p => new PerfilDocenteListResponseDto
                {
                    Id = p.Id,
                    PersonaId = p.PersonaId,
                    Cedula = p.Persona.Cedula,
                    Nombres = p.Persona.Nombres,
                    Apellidos = p.Persona.Apellidos,
                    TituloTercerNivel = p.TituloTercerNivel,
                    TituloCuartoNivel = p.TituloCuartoNivel,
                    TipoTrabajoTitulacion =
                        p.TipoTrabajoTitulacion.Nombre
                })
                .ToListAsync();
        });
    }

    public async Task<PerfilDocenteDetailResponseDto?> GetByIdAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.PerfilesDocentes
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => new PerfilDocenteDetailResponseDto
                {
                    Id = p.Id,
                    PersonaId = p.PersonaId,
                    Cedula = p.Persona.Cedula,
                    Nombres = p.Persona.Nombres,
                    Apellidos = p.Persona.Apellidos,
                    Correo = p.Persona.CorreoPersonal,

                    TituloTercerNivel = p.TituloTercerNivel,
                    TituloCuartoNivel = p.TituloCuartoNivel,

                    TipoTrabajoTitulacionId = p.TipoTrabajoTitulacionId,
                    TipoTrabajoTitulacion =
                        p.TipoTrabajoTitulacion.Nombre,

                    AreasConocimientoIds = p.AreasConocimiento
                        .Select(a => a.AreaConocimientoId)
                        .ToList(),

                    AreasConocimiento = p.AreasConocimiento
                        .Select(a => a.AreaConocimiento.Nombre)
                        .ToList()
                })
                .FirstOrDefaultAsync();
        });
    }

    public async Task<List<PersonaDisponibleResponseDto>>
        GetPersonasDisponiblesAsync()
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            var perfiles = _context.PerfilesDocentes
                .IgnoreQueryFilters();

            return await _context.Personas
                .AsNoTracking()
                .Where(p =>
                    p.Activo &&
                    p.Usuario != null &&
                    p.Usuario.Activo &&
                    !perfiles.Any(pd =>
                        pd.PersonaId == p.Id &&
                        pd.Activo))
                .OrderByDescending(p => p.Usuario!.FechaCreacion)
                .ThenByDescending(p => p.Usuario!.Id)
                .Select(p => new PersonaDisponibleResponseDto
                {
                    Id = p.Id,
                    Cedula = p.Cedula,
                    Nombres = p.Nombres,
                    Apellidos = p.Apellidos,
                    Correo = p.CorreoPersonal,

                    TienePerfilInactivo = perfiles.Any(pd =>
                        pd.PersonaId == p.Id &&
                        !pd.Activo)
                })
                .ToListAsync();
        });
    }

    public async Task<PerfilDocenteResponseDto?> CreateAsync(
        PerfilDocenteCreateRequestDto request)
    {
        return await _persistenceService.ExecuteInTransactionAsync(async () =>
        {
            // Verificar que la Persona exista y esté activa.
            var persona = await _context.Personas
                .FirstOrDefaultAsync(p =>
                    p.Id == request.PersonaId &&
                    p.Activo &&
                    p.Usuario != null &&
                    p.Usuario.Activo);

            if (persona is null)
                return null;

            // Buscar también perfiles inactivos.
            var perfilExistente = await _context.PerfilesDocentes
                .IgnoreQueryFilters()
                .Include(p => p.AreasConocimiento)
                .FirstOrDefaultAsync(p =>
                    p.PersonaId == request.PersonaId);

            // No permitir crear otro perfil si ya existe uno activo.
            if (perfilExistente is not null && perfilExistente.Activo)
                return null;

            // Validar tipo de trabajo de titulación.
            var tipoValido = await _context.TiposTrabajosTitulacion
                .AnyAsync(t => t.Id == request.TipoTrabajoTitulacionId);

            if (!tipoValido)
                return null;

            // Validar áreas de conocimiento.
            var areasIds = request.AreasConocimientoIds
                .Distinct()
                .ToList();

            var areasValidas = await _context.AreasConocimiento
                .CountAsync(a => areasIds.Contains(a.Id));

            if (areasValidas != areasIds.Count)
                return null;

            PerfilDocente perfil;

            if (perfilExistente is not null)
            {
                // Reactivar el perfil existente.
                perfil = perfilExistente;

                perfil.TituloTercerNivel = request.TituloTercerNivel;
                perfil.TituloCuartoNivel = request.TituloCuartoNivel;

                perfil.TipoTrabajoTitulacionId =
                    request.TipoTrabajoTitulacionId;

                perfil.Activo = true;

                perfil.AreasConocimiento.Clear();
            }
            else
            {
                // Crear un perfil nuevo.
                perfil = new PerfilDocente
                {
                    PersonaId = request.PersonaId,

                    TituloTercerNivel = request.TituloTercerNivel,
                    TituloCuartoNivel = request.TituloCuartoNivel,

                    TipoTrabajoTitulacionId =
                        request.TipoTrabajoTitulacionId,

                    Activo = true
                };

                _context.PerfilesDocentes.Add(perfil);
            }

            // Registrar las nuevas áreas de conocimiento.
            foreach (var areaId in areasIds)
            {
                perfil.AreasConocimiento.Add(
                    new PerfilDocenteAreaConocimiento
                    {
                        AreaConocimientoId = areaId
                    });
            }

            await _persistenceService.SaveChangesAsync();

            return new PerfilDocenteResponseDto
            {
                Id = perfil.Id,
                NombreCompleto =
                    $"{persona.Nombres} {persona.Apellidos}",
                Activo = perfil.Activo
            };
        });
    }

    public async Task<PerfilDocenteResponseDto?> UpdateAsync(
        int id,
        PerfilDocenteUpdateRequestDto request)
    {
        return await _persistenceService.ExecuteInTransactionAsync(async () =>
        {
            var perfil = await _context.PerfilesDocentes
                .Include(p => p.Persona)
                .Include(p => p.AreasConocimiento)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (perfil is null)
                return null;

            // Validar tipo de trabajo de titulación.
            var tipoValido = await _context.TiposTrabajosTitulacion
                .AnyAsync(t => t.Id == request.TipoTrabajoTitulacionId);

            if (!tipoValido)
                return null;

            // Validar áreas de conocimiento.
            var areasIds = request.AreasConocimientoIds
                .Distinct()
                .ToList();

            var areasValidas = await _context.AreasConocimiento
                .CountAsync(a => areasIds.Contains(a.Id));

            if (areasValidas != areasIds.Count)
                return null;

            perfil.TituloTercerNivel = request.TituloTercerNivel;
            perfil.TituloCuartoNivel = request.TituloCuartoNivel;

            perfil.TipoTrabajoTitulacionId =
                request.TipoTrabajoTitulacionId;

            // Reemplazar las áreas anteriores.
            perfil.AreasConocimiento.Clear();

            foreach (var areaId in areasIds)
            {
                perfil.AreasConocimiento.Add(
                    new PerfilDocenteAreaConocimiento
                    {
                        PerfilDocenteId = perfil.Id,
                        AreaConocimientoId = areaId
                    });
            }

            await _persistenceService.SaveChangesAsync();

            return new PerfilDocenteResponseDto
            {
                Id = perfil.Id,
                NombreCompleto =
                    $"{perfil.Persona.Nombres} {perfil.Persona.Apellidos}",
                Activo = perfil.Activo
            };
        });
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _persistenceService.ExecuteInTransactionAsync(async () =>
        {
            var perfil = await _context.PerfilesDocentes
                .FirstOrDefaultAsync(p => p.Id == id);

            if (perfil is null)
                return false;

            perfil.Activo = false;

            await _persistenceService.SaveChangesAsync();

            return true;
        });
    }

    public async Task<bool> TieneAsignacionesVigentesAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.Asignaciones
                .AsNoTracking()
                .AnyAsync(a => a.Usuario.Persona.PerfilDocente != null &&
                    a.Usuario.Persona.PerfilDocente.Id == id &&
                    a.FechaFinalizacion == null &&
                    a.EstadoAsignacionId == 2));
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.PerfilesDocentes
                .AnyAsync(p => p.Id == id);
        });
    }
}
