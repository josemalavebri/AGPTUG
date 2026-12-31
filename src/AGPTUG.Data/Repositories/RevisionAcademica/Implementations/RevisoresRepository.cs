
namespace AGPTUG.Data.Repositories.RevisionAcademica.Implementations;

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

    public async Task<List<RevisorListResponseDto>> GetAllAsync(OrderQueryDto? query = null)
    {
        var orden = query?.Orden ?? EOrderDirection.Desc;
        return await _persistenceService.ExecuteAsync(async () =>
        {
            var cicloId = await GetCicloVigenteIdAsync();

            if (!cicloId.HasValue)
                return [];

            var revisores = await GetRevisoresQuery(cicloId.Value)
                .OrderByDirection(orden, u => u.Id)
                .Select(u => new RevisorListResponseDto
                {
                    Id = u.Id,
                    Cedula = u.Persona.Cedula,
                    NombreCompleto =
                        u.Persona.Nombres + " " + u.Persona.Apellidos,
                    Correo = u.Persona.CorreoPersonal
                })
                .ToListAsync();

            if (revisores.Count == 0)
                return revisores;

            var usuariosIds = revisores
                .Select(r => r.Id)
                .ToList();

            var asignaciones = await GetAsignacionesActivasQuery(cicloId.Value)
                .Where(a => usuariosIds.Contains(a.UsuarioId))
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

            var revisiones = await ObtenerRevisionesActualesAsync(
                asignacionesIds);

            var ultimasRevisiones = ObtenerUltimasRevisiones(revisiones);

            var asignacionesPorUsuario = asignaciones
                .GroupBy(a => a.UsuarioId)
                .ToDictionary(g => g.Key, g => g.Select(a => a.Id).ToHashSet());

            var revisionesPorAsignacion = ultimasRevisiones
                .GroupBy(r => r.AsignacionId)
                .ToDictionary(g => g.Key, g => g.ToList());

            foreach (var revisor in revisores)
            {
                if (!asignacionesPorUsuario.TryGetValue(
                    revisor.Id, out var asignacionesRevisor))
                {
                    continue;
                }

                revisor.TotalAsignaciones = asignacionesRevisor.Count;

                var revisionesRevisor = asignacionesRevisor
                    .Where(revisionesPorAsignacion.ContainsKey)
                    .SelectMany(id => revisionesPorAsignacion[id])
                    .ToList();

                revisor.RevisionesPendientes = revisionesRevisor.Count(r =>
                    r.EstadoRevisionId == EstadoRevisionPendienteId);

                revisor.RevisionesEnProceso = revisionesRevisor.Count(r =>
                    r.EstadoRevisionId == EstadoRevisionEnProcesoId);

                revisor.RevisionesPendientesEstudiante = revisionesRevisor.Count(r =>
                    r.EstadoRevisionId == EstadoRevisionPendienteEstudianteId);

                revisor.RevisionesFinalizadas = revisionesRevisor.Count(r =>
                    r.EsFinal);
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
                    Telefono = u.Persona.Telefono
                })
                .FirstOrDefaultAsync();

            if (revisor is null)
                return null;

            var asignaciones = await GetAsignacionesActivasQuery(cicloId.Value)
                .Where(a => a.UsuarioId == id)
                .OrderByDescending(a => a.FechaAsignacion)
                .Select(a => new RevisorAsignacionResponseDto
                {
                    AsignacionId = a.Id,
                    PropuestaId = a.PropuestaId,

                    TituloPropuesta = a.Propuesta.Versiones
                        .Where(v => v.EsActual)
                        .Select(v => v.Titulo)
                        .FirstOrDefault() ?? string.Empty,

                    FechaAsignacion = a.FechaAsignacion
                })
                .ToListAsync();

            revisor.TotalAsignaciones = asignaciones.Count;

            if (asignaciones.Count == 0)
                return revisor;

            var asignacionesIds = asignaciones
                .Select(a => a.AsignacionId)
                .ToList();

            var revisiones = await ObtenerRevisionesActualesAsync(
                asignacionesIds);

            var ultimasRevisiones = ObtenerUltimasRevisiones(revisiones);

            var revisionesPorAsignacion = ultimasRevisiones
                .GroupBy(r => r.AsignacionId)
                .ToDictionary(g => g.Key, g => g.First());

            foreach (var asignacion in asignaciones)
            {
                if (!revisionesPorAsignacion.TryGetValue(
                    asignacion.AsignacionId, out var revision))
                {
                    asignacion.EstadoRevision = "Sin revisión";
                    continue;
                }

                asignacion.NumeroVersion = revision.NumeroVersion;
                asignacion.EstadoRevision = revision.NombreEstado;
            }

            revisor.RevisionesPendientes = ultimasRevisiones.Count(r =>
                r.EstadoRevisionId == EstadoRevisionPendienteId);

            revisor.RevisionesEnProceso = ultimasRevisiones.Count(r =>
                r.EstadoRevisionId == EstadoRevisionEnProcesoId);

            revisor.RevisionesPendientesEstudiante = ultimasRevisiones.Count(r =>
                r.EstadoRevisionId == EstadoRevisionPendienteEstudianteId);

            revisor.RevisionesFinalizadas = ultimasRevisiones.Count(r =>
                r.EsFinal);

            revisor.Asignaciones = asignaciones;

            return revisor;
        });
    }

    // ---------------------------------------------------------
    // CONSULTAS AUXILIARES
    // ---------------------------------------------------------

    private async Task<List<RevisionResumen>> ObtenerRevisionesActualesAsync(
        List<int> asignacionesIds)
    {
        if (asignacionesIds.Count == 0)
            return [];

        return await _context.Revisiones
            .AsNoTracking()
            .Where(r =>
                asignacionesIds.Contains(r.AsignacionId) &&
                r.VersionPropuesta.EsActual)
            .Select(r => new RevisionResumen
            {
                Id = r.Id,
                AsignacionId = r.AsignacionId,
                VersionPropuestaId = r.VersionPropuestaId,
                FechaRevision = r.FechaRevision,
                EstadoRevisionId = r.EstadoRevisionId,
                NombreEstado = r.EstadoRevision.Nombre,
                EsFinal = r.EstadoRevision.EsFinal,
                NumeroVersion = r.VersionPropuesta.NumeroVersion
            })
            .ToListAsync();
    }

    private static List<RevisionResumen> ObtenerUltimasRevisiones(
        IEnumerable<RevisionResumen> revisiones)
    {
        return revisiones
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
    }

    private IQueryable<Asignacion> GetAsignacionesActivasQuery(int cicloId)
    {
        return _context.Asignaciones
            .AsNoTracking()
            .Where(a =>
                a.FechaFinalizacion == null &&
                a.Propuesta.CicloAcademicoId == cicloId &&
                a.EstadoAsignacionId == EstadoAsignacionAsignadoId);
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

    private sealed class RevisionResumen
    {
        public int Id { get; init; }
        public int AsignacionId { get; init; }
        public int VersionPropuestaId { get; init; }
        public DateTime? FechaRevision { get; init; }
        public int EstadoRevisionId { get; init; }
        public string NombreEstado { get; init; } = string.Empty;
        public bool EsFinal { get; init; }
        public int NumeroVersion { get; init; }
    }
}
