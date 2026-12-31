namespace AGPTUG.Data.Repositories.RevisionAcademica.Implementations;

public class AsignacionesRepository : IAsignacionesRepository
{
    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;

    public AsignacionesRepository(AGPTUGDbContext context, IPersistenceService persistenceService)
    {
        _context = context;
        _persistenceService = persistenceService;
    }

    public async Task<List<AsignacionListResponseDto>> GetAllAsync(
        AsignacionQueryDto query)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            var asignaciones = _context.Asignaciones
                .AsNoTracking()
                .AsQueryable();

            if (query.UsuarioId.HasValue)
            {
                asignaciones = asignaciones.Where(a =>
                    a.UsuarioId == query.UsuarioId.Value);
            }

            if (query.EstadoAsignacionId.HasValue)
            {
                asignaciones = asignaciones.Where(a =>
                    a.EstadoAsignacionId == query.EstadoAsignacionId.Value);
            }

            if (query.CicloAcademicoId.HasValue)
            {
                asignaciones = asignaciones.Where(a =>
                    a.Propuesta.CicloAcademicoId ==
                    query.CicloAcademicoId.Value);
            }

            return await asignaciones
                .OrderByDirection(query.Orden, a => a.FechaAsignacion, a => a.Id)
                .Select(a => new AsignacionListResponseDto
                {
                    Id = a.Id,
                    PropuestaId = a.PropuestaId,

                    TituloPropuesta = a.Propuesta.Versiones
                        .Where(v => v.EsActual)
                        .Select(v => v.Titulo)
                        .FirstOrDefault()!,

                    UsuarioId = a.UsuarioId,

                    Revisor = a.Usuario.Persona.Nombres + " " +
                              a.Usuario.Persona.Apellidos,

                    EstadoAsignacionId = a.EstadoAsignacionId,
                    EstadoAsignacion = a.EstadoAsignacion.Nombre,
                    FechaAsignacion = a.FechaAsignacion
                })
                .ToListAsync();
        });
    }

    public async Task<AsignacionDetailResponseDto?> GetByIdAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Asignaciones
                .AsNoTracking()
                .Where(a => a.Id == id)
                .Select(a => new AsignacionDetailResponseDto
                {
                    Id = a.Id,
                    PropuestaId = a.PropuestaId,

                    TituloPropuesta = a.Propuesta.Versiones
                        .Where(v => v.EsActual)
                        .Select(v => v.Titulo)
                        .FirstOrDefault()!,

                    UsuarioId = a.UsuarioId,

                    Revisor = a.Usuario.Persona.Nombres + " " +
                              a.Usuario.Persona.Apellidos,

                    EstadoAsignacionId = a.EstadoAsignacionId,
                    EstadoAsignacion = a.EstadoAsignacion.Nombre,
                    FechaAsignacion = a.FechaAsignacion,

                    Revisiones = a.Revisiones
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
                        .ToList()
                })
                .FirstOrDefaultAsync();
        });
    }

    public async Task<AsignacionDetailResponseDto?> GetByPropuestaAsync(
        int propuestaId)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            var asignacionVigenteId = await _context.Asignaciones
                .AsNoTracking()
                .Where(a =>
                    a.PropuestaId == propuestaId &&
                    a.FechaFinalizacion == null)
                .OrderByDescending(a => a.FechaAsignacion)
                .Select(a => (int?)a.Id)
                .FirstOrDefaultAsync();

            if (!asignacionVigenteId.HasValue)
                return null;

            return await _context.Asignaciones
                .AsNoTracking()
                .Where(a => a.Id == asignacionVigenteId.Value)
                .Select(a => new AsignacionDetailResponseDto
                {
                    Id = a.Id,
                    PropuestaId = a.PropuestaId,

                    TituloPropuesta = a.Propuesta.Versiones
                        .Where(v => v.EsActual)
                        .Select(v => v.Titulo)
                        .FirstOrDefault()!,

                    UsuarioId = a.UsuarioId,

                    Revisor = a.Usuario.Persona.Nombres + " " +
                              a.Usuario.Persona.Apellidos,

                    EstadoAsignacionId = a.EstadoAsignacionId,
                    EstadoAsignacion = a.EstadoAsignacion.Nombre,
                    FechaAsignacion = a.FechaAsignacion,

                    Revisiones = a.Revisiones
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
                        .ToList()
                })
                .FirstOrDefaultAsync();
        });
    }

    public async Task<AsignacionDetailResponseDto?> CreateAsync(
        AsignacionCreateRequestDto request)
    {
        var versionPropuestaId = await _persistenceService.ExecuteAsync(
            async () => await _context.VersionesPropuestas
                .Where(v =>
                    v.PropuestaId == request.PropuestaId &&
                    v.EsActual)
                .Select(v => (int?)v.Id)
                .SingleOrDefaultAsync());

        if (!versionPropuestaId.HasValue)
        {
            throw new InvalidOperationException(
                "La propuesta no tiene una versión actual para revisar.");
        }

        var asignacion = new Asignacion
        {
            PropuestaId = request.PropuestaId,
            UsuarioId = request.UsuarioId,
            EstadoAsignacionId = 2
        };

        var revision = new Revision
        {
            VersionPropuestaId = versionPropuestaId.Value,
            EstadoRevisionId = 1,
            Observaciones =
            [
                new Observacion
            {
                Contenido = "Se comienza el proceso de revisión"
            }
            ]
        };

        asignacion.Revisiones.Add(revision);

        _context.Asignaciones.Add(asignacion);

        await _persistenceService.SaveChangesAsync();

        return await GetByIdAsync(asignacion.Id);
    }

    public async Task<bool> ExistsByPropuestaAsync(int propuestaId)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Asignaciones
                .AnyAsync(a => a.PropuestaId == propuestaId);
        });
    }

    public Task<bool> HasRevisionsByPropuestaAsync(int propuestaId) =>
        _persistenceService.ExecuteAsync(() => _context.Revisiones
            .IgnoreQueryFilters()
            .AnyAsync(r => r.Asignacion.PropuestaId == propuestaId));

    public Task<bool> ExistsAsync(int id)
    {
        return _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Asignaciones
                .AnyAsync(a => a.Id == id);
        });
    }

}
