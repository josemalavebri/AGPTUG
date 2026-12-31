
namespace AGPTUG.Data.Repositories.RevisionAcademica.Implementations;

public class RevisionesRepository : IRevisionesRepository
{
    private const int EstadoRevisionPendienteId = 1;
    private const int EstadoRevisionCambioRevisorId = 3;
    private const int EstadoAsignacionCambioRevisorId = 3;


    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;

    public RevisionesRepository(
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

            var ultimasRevisionesIds = revisiones
                .GroupBy(r => r.VersionPropuestaId)
                .Select(g => g
                    .OrderByDescending(r => r.FechaRevision)
                    .ThenByDescending(r => r.Id)
                    .Select(r => r.Id)
                    .First());

            return await revisiones
                .Where(r => ultimasRevisionesIds.Contains(r.Id))
                .OrderByDirection(query.Orden, r => r.FechaRevision, r => r.Id)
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
    int usuarioId, OrderQueryDto? query = null)
    {
        var orden = query?.Orden ?? EOrderDirection.Desc;
        return await _persistenceService.ExecuteAsync(async () =>
        {
            var revisionesUsuario = _context.Revisiones
                .AsNoTracking()
                .Where(r => r.Asignacion.UsuarioId == usuarioId);

            var ultimasRevisionesIds = revisionesUsuario
                .GroupBy(r => r.VersionPropuesta.PropuestaId)
                .Select(g => g
                    .OrderByDescending(r => r.FechaRevision)
                    .ThenByDescending(r => r.Id)
                    .Select(r => r.Id)
                    .First());

            return await _context.Revisiones
                .AsNoTracking()
                .Where(r => ultimasRevisionesIds.Contains(r.Id))
                .OrderByDirection(orden, r => r.Asignacion.FechaAsignacion, r => r.Id)
                .Select(r => new RevisionListResponseDto
                {
                    Id = r.Id,

                    AsignacionId = r.AsignacionId,

                    PropuestaId = r.VersionPropuesta.PropuestaId,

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
                            Nombres = p.Estudiante.Persona.Nombres,
                            Apellidos = p.Estudiante.Persona.Apellidos,
                            Cedula = p.Estudiante.Persona.Cedula
                        })
                        .ToList()
                })
                .ToListAsync();
        });
    }
    public async Task<RevisionDetailResponseDto?> GetDetailByAsignacionAsync(
    int asignacionId)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            var asignacion = await _context.Asignaciones
                .AsNoTracking()
                .Where(a => a.Id == asignacionId)
                .Select(a => new RevisionAsignacionDetailResponseDto
                {
                    Id = a.Id,
                    UsuarioId = a.UsuarioId,

                    Revisor = a.Usuario.Persona.Nombres + " "
                        + a.Usuario.Persona.Apellidos,

                    EstadoAsignacionId = a.EstadoAsignacionId,
                    EstadoAsignacion = a.EstadoAsignacion.Nombre,

                    FechaAsignacion = a.FechaAsignacion,
                    FechaFinalizacion = a.FechaFinalizacion
                })
                .FirstOrDefaultAsync();

            if (asignacion is null)
                return null;

            var propuesta = await _context.Propuestas
                .AsNoTracking()
                .Where(p => p.Asignaciones.Any(a => a.Id == asignacionId))
                .Select(p => new RevisionPropuestaDetailResponseDto
                {
                    Id = p.Id,
                    FechaRegistro = p.FechaRegistro,
                    Activa = p.Activo,
                    CicloAcademicoId = p.CicloAcademicoId,
                    CicloAcademico = p.CicloAcademico.Nombre,
                    PropuestaPilotoAntecedenteId = p.PropuestaPilotoAntecedenteId,

                    Participantes = p.Participaciones
                        .Where(participacion =>
                            participacion.CicloAcademicoId == p.CicloAcademicoId)
                        .Select(participacion =>
                            new RevisionParticipanteResponseDto
                            {
                                EstudianteId = participacion.EstudianteId,
                                Cedula = participacion.Estudiante.Persona.Cedula,
                                Nombres = participacion.Estudiante.Persona.Nombres,
                                Apellidos = participacion.Estudiante.Persona.Apellidos,
                                Correo = participacion.Estudiante.Persona.CorreoInstitucional ?? string.Empty
                            })
                        .ToList()
                })
                .FirstOrDefaultAsync();

            if (propuesta is null)
                return null;

            var versiones = await _context.VersionesPropuestas
                .AsNoTracking()
                .Where(v => v.PropuestaId == propuesta.Id)
                .OrderByDescending(v => v.NumeroVersion)
                .Select(v => new RevisionVersionDetailResponseDto
                {
                    Id = v.Id,
                    NumeroVersion = v.NumeroVersion,
                    VersionAnteriorId = v.VersionAnteriorId,
                    SublineaInvestigacionId = v.SublineaInvestigacionId,
                    SublineaInvestigacion = v.SublineaInvestigacion.Nombre,
                    Titulo = v.Titulo,
                    ObjetivoGeneral = v.ObjetivoGeneral,
                    ObjetivosEspecificos = v.ObjetivosEspecificos,
                    Alcance = v.Alcance,
                    Documento = v.Documento,
                    FechaCreacion = v.FechaCreacion,
                    EsActual = v.EsActual
                })
                .ToListAsync();

            var historial = await _context.Revisiones
                .AsNoTracking()
                .Where(r => r.AsignacionId == asignacionId)
                .OrderByDescending(r => r.FechaRevision)
                .Select(r => new RevisionHistorialResponseDto
                {
                    Id = r.Id,
                    VersionPropuestaId = r.VersionPropuestaId,
                    NumeroVersion = r.VersionPropuesta.NumeroVersion,
                    EstadoRevisionId = r.EstadoRevisionId,
                    EstadoRevision = r.EstadoRevision.Nombre,
                    FechaRevision = r.FechaRevision,

                    Observaciones = r.Observaciones
                        .OrderBy(o => o.FechaObservacion)
                        .Select(o => new RevisionObservacionResponseDto
                        {
                            Id = o.Id,
                            Contenido = o.Contenido,
                            FechaObservacion = o.FechaObservacion
                        })
                        .ToList()
                })
                .ToListAsync();

            return new RevisionDetailResponseDto
            {
                Asignacion = asignacion,
                Propuesta = propuesta,
                Versiones = versiones,
                Historial = historial
            };
        });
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
        int asignacionId,
        RevisionCreateRequestDto request)
    {
        var revision = new Revision
        {
            VersionPropuestaId = request.VersionPropuestaId,
            AsignacionId = asignacionId,
            EstadoRevisionId = request.EstadoRevisionId,
            Observaciones =
            [
                new Observacion
            {
                Contenido = request.Observacion
            }
            ]
        };

        _context.Revisiones.Add(revision);

        await _persistenceService.SaveChangesAsync();

        return await GetByIdAsync(revision.Id);
    }

    public async Task<RevisionResponseDto?> RequestReviewerChangeAsync(
    int asignacionId,
    RevisionCreateRequestDto request)
    {
        return await _persistenceService.ExecuteInTransactionAsync(async () =>
        {
            var asignacion = await _context.Asignaciones
                .FirstOrDefaultAsync(a => a.Id == asignacionId);

            if (asignacion is null)
                return null;

            var revision = new Revision
            {
                VersionPropuestaId = request.VersionPropuestaId,
                AsignacionId = asignacionId,
                EstadoRevisionId = EstadoRevisionCambioRevisorId,
                Observaciones =
                [
                    new Observacion
                {
                    Contenido = request.Observacion
                }
                ]
            };

            asignacion.EstadoAsignacionId =
                EstadoAsignacionCambioRevisorId;

            _context.Revisiones.Add(revision);

            await _persistenceService.SaveChangesAsync();

            return await GetByIdAsync(revision.Id);
        });
    }

    public async Task<bool> UpdateAsync(
        int id,
        RevisionUpdateRequestDto request)
    {
        var revision = await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Revisiones
                .Include(r => r.Asignacion)
                .FirstOrDefaultAsync(r => r.Id == id);
        });

        if (revision is null)
            return false;

        revision.EstadoRevisionId = request.EstadoRevisionId;

        if (request.EstadoAsignacionId.HasValue)
        {
            revision.Asignacion.EstadoAsignacionId =
                request.EstadoAsignacionId.Value;
        }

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
