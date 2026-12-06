
namespace AGPTUG.Data.Repositories.Implementations;

public class RevisorRepository : IRevisorRepository
{
    private const int RolRevisorId = 1;
    private const int EstadoCicloVigenteId = 1;

    private const int EstadoRevisionPendienteId = 1;
    private const int EstadoRevisionEnProcesoId = 2;
    private const int EstadoRevisionPendienteEstudianteId = 4;

    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;

    public RevisorRepository(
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

            var revisores = await GetRevisoresQuery(cicloId.Value)
                .OrderBy(u => u.Persona.Apellidos)
                .ThenBy(u => u.Persona.Nombres)
                .Select(u => new RevisorListResponseDto
                {
                    Id = u.Id,
                    Cedula = u.Persona.Cedula,
                    NombreCompleto =
                        u.Persona.Nombres + " " + u.Persona.Apellidos,
                    Correo = u.Persona.CorreoPersonal,

                    TotalAsignaciones = u.Asignaciones.Count(a =>
                        a.FechaFinalizacion == null &&
                        a.Propuesta.CicloAcademicoId == cicloId.Value),

                    RevisionesPendientes = u.Asignaciones
                        .Where(a =>
                            a.FechaFinalizacion == null &&
                            a.Propuesta.CicloAcademicoId == cicloId.Value)
                        .SelectMany(a => a.Revisiones)
                        .Count(r =>
                            r.VersionPropuesta.EsActual &&
                            r.EstadoRevisionId == EstadoRevisionPendienteId),

                    RevisionesEnProceso = u.Asignaciones
                        .Where(a =>
                            a.FechaFinalizacion == null &&
                            a.Propuesta.CicloAcademicoId == cicloId.Value)
                        .SelectMany(a => a.Revisiones)
                        .Count(r =>
                            r.VersionPropuesta.EsActual &&
                            r.EstadoRevisionId == EstadoRevisionEnProcesoId),

                    RevisionesPendientesEstudiante = u.Asignaciones
                        .Where(a =>
                            a.FechaFinalizacion == null &&
                            a.Propuesta.CicloAcademicoId == cicloId.Value)
                        .SelectMany(a => a.Revisiones)
                        .Count(r =>
                            r.VersionPropuesta.EsActual &&
                            r.EstadoRevisionId ==
                                EstadoRevisionPendienteEstudianteId),

                    RevisionesFinalizadas = u.Asignaciones
                        .Where(a =>
                            a.FechaFinalizacion == null &&
                            a.Propuesta.CicloAcademicoId == cicloId.Value)
                        .SelectMany(a => a.Revisiones)
                        .Count(r =>
                            r.VersionPropuesta.EsActual &&
                            r.EstadoRevision.EsFinal)
                })
                .ToListAsync();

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
                        a.Propuesta.CicloAcademicoId == cicloId.Value),

                    RevisionesPendientes = u.Asignaciones
                        .Where(a =>
                            a.FechaFinalizacion == null &&
                            a.Propuesta.CicloAcademicoId == cicloId.Value)
                        .SelectMany(a => a.Revisiones)
                        .Count(r =>
                            r.VersionPropuesta.EsActual &&
                            r.EstadoRevisionId == EstadoRevisionPendienteId),

                    RevisionesEnProceso = u.Asignaciones
                        .Where(a =>
                            a.FechaFinalizacion == null &&
                            a.Propuesta.CicloAcademicoId == cicloId.Value)
                        .SelectMany(a => a.Revisiones)
                        .Count(r =>
                            r.VersionPropuesta.EsActual &&
                            r.EstadoRevisionId == EstadoRevisionEnProcesoId),

                    RevisionesPendientesEstudiante = u.Asignaciones
                        .Where(a =>
                            a.FechaFinalizacion == null &&
                            a.Propuesta.CicloAcademicoId == cicloId.Value)
                        .SelectMany(a => a.Revisiones)
                        .Count(r =>
                            r.VersionPropuesta.EsActual &&
                            r.EstadoRevisionId ==
                                EstadoRevisionPendienteEstudianteId),

                    RevisionesFinalizadas = u.Asignaciones
                        .Where(a =>
                            a.FechaFinalizacion == null &&
                            a.Propuesta.CicloAcademicoId == cicloId.Value)
                        .SelectMany(a => a.Revisiones)
                        .Count(r =>
                            r.VersionPropuesta.EsActual &&
                            r.EstadoRevision.EsFinal),

                    Asignaciones = u.Asignaciones
                        .Where(a =>
                            a.FechaFinalizacion == null &&
                            a.Propuesta.CicloAcademicoId == cicloId.Value)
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
                                .Where(r => r.VersionPropuesta.EsActual)
                                .Select(r =>
                                    (int?)r.VersionPropuesta.NumeroVersion)
                                .FirstOrDefault(),

                            EstadoRevision = a.Revisiones
                                .Where(r => r.VersionPropuesta.EsActual)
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
                    a.Propuesta.CicloAcademicoId == cicloId));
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
