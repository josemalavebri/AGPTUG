namespace AGPTUG.Data.Repositories.Implementations;

public class RevisionRepository : IRevisionRepository
{
    private const int EstadoRevisionPendienteId = 1;

    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;

    public RevisionRepository(
        AGPTUGDbContext context,
        IPersistenceService persistenceService)
    {
        _context = context;
        _persistenceService = persistenceService;
    }

    public async Task<List<RevisionResponseDto>> GetAllAsync(
        RevisionQueryDto query)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            var revisiones = _context.Revisiones
                .AsNoTracking()
                .AsQueryable();

            if (query.AsignacionId.HasValue)
            {
                revisiones = revisiones.Where(r =>
                    r.AsignacionId == query.AsignacionId.Value);
            }

            if (query.VersionPropuestaId.HasValue)
            {
                revisiones = revisiones.Where(r =>
                    r.VersionPropuestaId == query.VersionPropuestaId.Value);
            }

            if (query.EstadoRevisionId.HasValue)
            {
                revisiones = revisiones.Where(r =>
                    r.EstadoRevisionId == query.EstadoRevisionId.Value);
            }

            return await revisiones
                .OrderByDescending(r => r.FechaRevision)
                .Select(r => new RevisionResponseDto
                {
                    Id = r.Id,
                    VersionPropuestaId = r.VersionPropuestaId,
                    NumeroVersion = r.VersionPropuesta.NumeroVersion,
                    AsignacionId = r.AsignacionId,
                    EstadoRevisionId = r.EstadoRevisionId,
                    EstadoRevision = r.EstadoRevision.Nombre,
                    Fecha = r.FechaRevision,

                    Observaciones = r.Observaciones
                        .OrderBy(o => o.FechaObservacion)
                        .Select(o => new ObservacionResponseDto
                        {
                            Id = o.Id,
                            RevisionId = o.RevisionId,
                            Contenido = o.Contenido,
                            Fecha = o.FechaObservacion
                        })
                        .ToList()
                })
                .ToListAsync();
        });
    }

    public async Task<List<RevisionListResponseDto>> GetAllByUsuarioAsync(
            int usuarioId)
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.Revisiones
                .AsNoTracking()
                .Where(r => r.Asignacion.UsuarioId == usuarioId)
                .OrderByDescending(r => r.Asignacion.FechaAsignacion)
                .Select(r => new RevisionListResponseDto
                {
                    Id = r.Id,

                    AsignacionId = r.AsignacionId,

                    PropuestaId = r.Asignacion.PropuestaId,

                    VersionPropuestaId = r.VersionPropuestaId,

                    NumeroVersion = r.VersionPropuesta.NumeroVersion,

                    Titulo = r.VersionPropuesta.Titulo,

                    FechaAsignacion = r.Asignacion.FechaAsignacion,

                    EstadoAsignacion =
                        r.Asignacion.EstadoAsignacion.Nombre,

                    EstadoRevision = r.EstadoRevision.Nombre,

                    Estudiantes = r.Asignacion.Propuesta.Participaciones
                        .Select(p => new RevisionEstudianteResponseDto
                        {
                            Id = p.EstudianteId,
                            Nombres = p.Estudiante.Nombres,
                            Apellidos = p.Estudiante.Apellidos,
                            Cedula = p.Estudiante.Cedula
                        })
                        .ToList()
                })
                .ToListAsync());
    }

    public async Task<RevisionResponseDto?> GetByIdAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Revisiones
                .AsNoTracking()
                .Where(r => r.Id == id)
                .Select(r => new RevisionResponseDto
                {
                    Id = r.Id,
                    VersionPropuestaId = r.VersionPropuestaId,
                    NumeroVersion = r.VersionPropuesta.NumeroVersion,
                    AsignacionId = r.AsignacionId,
                    EstadoRevisionId = r.EstadoRevisionId,
                    EstadoRevision = r.EstadoRevision.Nombre,
                    Fecha = r.FechaRevision,

                    Observaciones = r.Observaciones
                        .OrderBy(o => o.FechaObservacion)
                        .Select(o => new ObservacionResponseDto
                        {
                            Id = o.Id,
                            RevisionId = o.RevisionId,
                            Contenido = o.Contenido,
                            Fecha = o.FechaObservacion
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();
        });
    }

    public async Task<RevisionResponseDto?> CreateAsync(
        RevisionCreateRequestDto request)
    {
        var revision = new Revision
        {
            VersionPropuestaId = request.VersionPropuestaId,
            AsignacionId = request.AsignacionId,
            EstadoRevisionId = EstadoRevisionPendienteId
        };

        _context.Revisiones.Add(revision);

        await _persistenceService.SaveChangesAsync();

        return await GetByIdAsync(revision.Id);
    }

    public async Task<bool> UpdateAsync(
        int id,
        RevisionUpdateRequestDto request)
    {
        var revision = await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Revisiones
                .FirstOrDefaultAsync(r => r.Id == id);
        });

        if (revision is null)
            return false;

        revision.EstadoRevisionId = request.EstadoRevisionId;

        await _persistenceService.SaveChangesAsync();

        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Revisiones
                .AnyAsync(r => r.Id == id);
        });
    }

    public async Task<bool> ExistsByVersionAsync(
        int versionPropuestaId)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Revisiones
                .AnyAsync(r =>
                    r.VersionPropuestaId == versionPropuestaId);
        });
    }

    public async Task<List<ObservacionResponseDto>> GetObservacionesAsync(
        int revisionId)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Observaciones
                .AsNoTracking()
                .Where(o => o.RevisionId == revisionId)
                .OrderBy(o => o.FechaObservacion)
                .Select(o => new ObservacionResponseDto
                {
                    Id = o.Id,
                    RevisionId = o.RevisionId,
                    Contenido = o.Contenido,
                    Fecha = o.FechaObservacion
                })
                .ToListAsync();
        });
    }

    public async Task<ObservacionResponseDto?> CreateObservacionAsync(
        ObservacionCreateRequestDto request)
    {
        var observacion = new Observacion
        {
            RevisionId = request.RevisionId,
            Contenido = request.Contenido
        };

        _context.Observaciones.Add(observacion);

        await _persistenceService.SaveChangesAsync();

        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Observaciones
                .AsNoTracking()
                .Where(o => o.Id == observacion.Id)
                .Select(o => new ObservacionResponseDto
                {
                    Id = o.Id,
                    RevisionId = o.RevisionId,
                    Contenido = o.Contenido,
                    Fecha = o.FechaObservacion
                })
                .FirstOrDefaultAsync();
        });
    }
}