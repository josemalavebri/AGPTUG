
namespace AGPTUG.Data.Repositories.Revisores.Implementations;

public class RevisoresRepository : IRevisoresRepository
{
    private const int RolRevisorId = 1;
    private const int EstadoCicloVigenteId = 1;

    private const int EstadoAsignacionAsignadoId = 2;

    private const int EstadoRevisionPendienteId = 1;
    private const int EstadoRevisionEnProcesoId = 2;
    private const int EstadoRevisionPendienteEstudianteId = 4;

    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;

    public RevisoresRepository(
        AGPTUGDbContext context,
        IPersistenceService persistenceService)
    {
        _context = context;
        _persistenceService = persistenceService;
    }

    public async Task<List<RevisorListResponseDto>> GetAllAsync()
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            var cicloId = await GetCicloVigenteIdAsync();

            if (!cicloId.HasValue)
                return [];

            // Obtener revisores.
            var revisores = await GetRevisoresQuery(cicloId.Value)
                .OrderBy(u => u.Persona.Apellidos)
                .ThenBy(u => u.Persona.Nombres)
                .Select(u => new RevisorListResponseDto
                {
                    Id = u.Id,
                    Cedula = u.Persona.Cedula,
                    NombreCompleto = u.Persona.Nombres + " " + u.Persona.Apellidos,
                    Correo = u.Persona.CorreoPersonal
                })
                .ToListAsync();

            if (revisores.Count == 0)
                return revisores;

            var usuariosIds = revisores
                .Select(r => r.Id)
                .ToList();

            // Obtener asignaciones activas de los revisores.
            var asignaciones = await _context.Asignaciones
                .AsNoTracking()
                .Where(a =>
                    usuariosIds.Contains(a.UsuarioId) &&
                    a.FechaFinalizacion == null &&
                    a.Propuesta.CicloAcademicoId == cicloId.Value &&
                    a.EstadoAsignacionId == EstadoAsignacionAsignadoId)
                .Select(a => new
                {
                    a.Id,
                    a.UsuarioId
                })
                .ToListAsync();

            if (asignaciones.Count == 0)
                return revisores;

            var asignacionesIds = asignaciones
                .Select(a => a.Id)
                .ToList();

            // Obtener revisiones de las versiones actuales.
            var revisiones = await _context.Revisiones
                .AsNoTracking()
                .Where(r =>
                    asignacionesIds.Contains(r.AsignacionId) &&
                    r.VersionPropuesta.EsActual)
                .Select(r => new
                {
                    r.Id,
                    r.AsignacionId,
                    r.VersionPropuestaId,
                    r.FechaRevision,
                    r.EstadoRevisionId
                })
                .ToListAsync();

            // Obtener únicamente la última revisión por asignación y versión.
            var ultimasRevisiones = revisiones
                .GroupBy(r => new
                {
                    r.AsignacionId,
                    r.VersionPropuestaId
                })
                .Select(g => g
                    .OrderByDescending(r => r.FechaRevision)
                    .ThenByDescending(r => r.Id)
                    .First())
                .ToList();

            // Construir los indicadores de cada revisor.
            foreach (var revisor in revisores)
            {
                var asignacionesRevisor = asignaciones
                    .Where(a => a.UsuarioId == revisor.Id)
                    .ToList();

                var asignacionesRevisorIds = asignacionesRevisor
                    .Select(a => a.Id)
                    .ToHashSet();

                var revisionesRevisor = ultimasRevisiones
                    .Where(r => asignacionesRevisorIds.Contains(r.AsignacionId))
                    .ToList();

                revisor.TotalAsignaciones = asignacionesRevisor.Count;

                revisor.RevisionesPendientes = revisionesRevisor.Count(r =>
                    r.EstadoRevisionId == EstadoRevisionPendienteId);

                revisor.RevisionesEnProceso = revisionesRevisor.Count(r =>
                    r.EstadoRevisionId == EstadoRevisionEnProcesoId);

                revisor.RevisionesPendientesEstudiante = revisionesRevisor.Count(r =>
                    r.EstadoRevisionId == EstadoRevisionPendienteEstudianteId);

                revisor.RevisionesFinalizadas = revisionesRevisor.Count(r =>
                    r.EstadoRevisionId == 5 ||
                    r.EstadoRevisionId == 6);
            }

            return revisores;
        });
    }
    public async Task<RevisorDetailResponseDto?> GetByIdAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            var cicloId = await GetCicloVigenteIdAsync();

            if (!cicloId.HasValue)
                return null;

            var revisor = await GetRevisoresQuery(cicloId.Value)
                .Where(u => u.Id == id)
                .Select(u => new RevisorDetailResponseDto
                {
                    Id = u.Id,
                    Cedula = u.Persona.Cedula,
                    NombreCompleto =
                        u.Persona.Nombres + " " + u.Persona.Apellidos,
                    Correo = u.Persona.CorreoPersonal,
                    Telefono = u.Persona.Telefono,

                    TotalAsignaciones = u.Asignaciones.Count(a =>
                        a.FechaFinalizacion == null &&
                        a.Propuesta.CicloAcademicoId == cicloId.Value &&
                        a.EstadoAsignacionId == EstadoAsignacionAsignadoId),

                    RevisionesPendientes = u.Asignaciones
                        .Where(a =>
                            a.FechaFinalizacion == null &&
                            a.Propuesta.CicloAcademicoId == cicloId.Value &&
                            a.EstadoAsignacionId == EstadoAsignacionAsignadoId)
                        .SelectMany(a => a.Revisiones)
                        .Count(r =>
                            r.VersionPropuesta.EsActual &&
                            r.EstadoRevisionId == EstadoRevisionPendienteId &&
                            EsUltimaRevision(r)),

                    RevisionesEnProceso = u.Asignaciones
                        .Where(a =>
                            a.FechaFinalizacion == null &&
                            a.Propuesta.CicloAcademicoId == cicloId.Value &&
                            a.EstadoAsignacionId == EstadoAsignacionAsignadoId)
                        .SelectMany(a => a.Revisiones)
                        .Count(r =>
                            r.VersionPropuesta.EsActual &&
                            r.EstadoRevisionId == EstadoRevisionEnProcesoId &&
                            EsUltimaRevision(r)),

                    RevisionesPendientesEstudiante = u.Asignaciones
                        .Where(a =>
                            a.FechaFinalizacion == null &&
                            a.Propuesta.CicloAcademicoId == cicloId.Value &&
                            a.EstadoAsignacionId == EstadoAsignacionAsignadoId)
                        .SelectMany(a => a.Revisiones)
                        .Count(r =>
                            r.VersionPropuesta.EsActual &&
                            r.EstadoRevisionId == EstadoRevisionPendienteEstudianteId &&
                            EsUltimaRevision(r)),

                    RevisionesFinalizadas = u.Asignaciones
                        .Where(a =>
                            a.FechaFinalizacion == null &&
                            a.Propuesta.CicloAcademicoId == cicloId.Value &&
                            a.EstadoAsignacionId == EstadoAsignacionAsignadoId)
                        .SelectMany(a => a.Revisiones)
                        .Count(r =>
                            r.VersionPropuesta.EsActual &&
                            r.EstadoRevision.EsFinal &&
                            EsUltimaRevision(r)),

                    Asignaciones = u.Asignaciones
                        .Where(a =>
                            a.FechaFinalizacion == null &&
                            a.Propuesta.CicloAcademicoId == cicloId.Value &&
                            a.EstadoAsignacionId == EstadoAsignacionAsignadoId)
                        .OrderByDescending(a => a.FechaAsignacion)
                        .Select(a => new RevisorAsignacionResponseDto
                        {
                            AsignacionId = a.Id,
                            PropuestaId = a.PropuestaId,

                            TituloPropuesta = a.Propuesta.Versiones
                                .Where(v => v.EsActual)
                                .Select(v => v.Titulo)
                                .FirstOrDefault() ?? string.Empty,

                            NumeroVersion = a.Revisiones
                                .Where(r =>
                                    r.VersionPropuesta.EsActual &&
                                    EsUltimaRevision(r))
                                .Select(r =>
                                    (int?)r.VersionPropuesta.NumeroVersion)
                                .FirstOrDefault(),

                            EstadoRevision = a.Revisiones
                                .Where(r =>
                                    r.VersionPropuesta.EsActual &&
                                    EsUltimaRevision(r))
                                .OrderByDescending(r => r.FechaRevision)
                                .ThenByDescending(r => r.Id)
                                .Select(r => r.EstadoRevision.Nombre)
                                .FirstOrDefault() ?? "Sin revisión",

                            FechaAsignacion = a.FechaAsignacion
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();

            return revisor;
        });
    }

    private static bool EsUltimaRevision(Revision revision)
    {
        return !revision.Asignacion.Revisiones.Any(otra =>
            otra.VersionPropuestaId == revision.VersionPropuestaId &&
            (
                otra.FechaRevision > revision.FechaRevision ||
                (
                    otra.FechaRevision == revision.FechaRevision &&
                    otra.Id > revision.Id
                )
            ));
    }

    private IQueryable<Usuario> GetRevisoresQuery(int cicloId)
    {
        return _context.Usuarios
            .AsNoTracking()
            .Where(u =>
                u.Activo &&
                u.Persona.Activo &&
                u.UsuariosRoles.Any(ur =>
                    ur.RolId == RolRevisorId &&
                    ur.Activo) &&
                u.Asignaciones.Any(a =>
                    a.FechaFinalizacion == null &&
                    a.Propuesta.CicloAcademicoId == cicloId &&
                    a.EstadoAsignacionId == EstadoAsignacionAsignadoId));
    }

    private async Task<int?> GetCicloVigenteIdAsync()
    {
        return await _context.CiclosAcademicos
            .AsNoTracking()
            .Where(c => c.EstadoCicloId == EstadoCicloVigenteId)
            .Select(c => (int?)c.Id)
            .FirstOrDefaultAsync();
    }
}
