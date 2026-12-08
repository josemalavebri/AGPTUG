

namespace AGPTUG.Data.Repositories.Implementations;

public class SeguimientoGestionRepository : ISeguimientoGestionRepository
{
    private const int EstadoCicloVigenteId = 1;
    private const int EstadoAsignacionCambioId = 3;
    private const int EstadoRevisionPendienteEstudianteId = 4;
    private const int EstadoRevisionPendienteId = 1;
    private const int EstadoRevisionEnProcesoId = 2;
    private const int RolRevisorId = 1;

    private readonly AGPTUGDbContext _context;

    public SeguimientoGestionRepository(AGPTUGDbContext context)
    {
        _context = context;
    }

    public async Task<SeguimientoGestionResponseDto> GetSeguimientoGestionAsync()
    {
        var cicloAcademicoId = await GetCicloVigenteIdAsync();

        if (cicloAcademicoId == null)
        {
            return new SeguimientoGestionResponseDto();
        }

        var novedades = await GetNovedadesAsync(cicloAcademicoId.Value);
        var revisiones = await GetRevisionesAsync(cicloAcademicoId.Value);
        var revisores = await GetRevisoresAsync(cicloAcademicoId.Value);

        return new SeguimientoGestionResponseDto
        {
            Novedades = novedades,
            Revisiones = revisiones,
            Revisores = revisores
        };
    }

    private async Task<int?> GetCicloVigenteIdAsync()
    {
        return await _context.CiclosAcademicos
            .AsNoTracking()
            .Where(c => c.EstadoCicloId == EstadoCicloVigenteId)
            .Select(c => (int?)c.Id)
            .FirstOrDefaultAsync();
    }

    private async Task<List<DashboardNovedadResponseDto>> GetNovedadesAsync(
        int cicloAcademicoId)
    {
        var novedades = new List<DashboardNovedadResponseDto>();

        var cambiosAsignacion = await _context.Asignaciones
            .AsNoTracking()
            .Where(a =>
                a.Propuesta.CicloAcademicoId == cicloAcademicoId &&
                a.FechaFinalizacion == null &&
                a.EstadoAsignacionId == EstadoAsignacionCambioId)
            .Select(a => new DashboardNovedadResponseDto
            {
                PropuestaId = a.PropuestaId,
                TituloPropuesta = a.Propuesta.Versiones
                    .Where(v => v.EsActual)
                    .Select(v => v.Titulo)
                    .FirstOrDefault() ?? string.Empty,
                Tipo = "Cambio de asignación",
                Prioridad = "Alta",
                Descripcion = "La asignación requiere un nuevo revisor.",
                Fecha = a.FechaAsignacion
            })
            .ToListAsync();

        var propuestasSinRevisor = await _context.Propuestas
            .AsNoTracking()
            .Where(p =>
                p.CicloAcademicoId == cicloAcademicoId &&
                !p.Asignaciones.Any(a =>
                    a.FechaFinalizacion == null))
            .Select(p => new DashboardNovedadResponseDto
            {
                PropuestaId = p.Id,
                TituloPropuesta = p.Versiones
                    .Where(v => v.EsActual)
                    .Select(v => v.Titulo)
                    .FirstOrDefault() ?? string.Empty,
                Tipo = "Sin revisor",
                Prioridad = "Alta",
                Descripcion = "La propuesta todavía no tiene un revisor asignado.",
                Fecha = p.FechaRegistro
            })
            .ToListAsync();

        var revisionesPendientesEstudiante = await _context.Revisiones
            .AsNoTracking()
            .Where(r =>
                r.VersionPropuesta.EsActual &&
                r.VersionPropuesta.Propuesta.CicloAcademicoId == cicloAcademicoId &&
                r.EstadoRevisionId == EstadoRevisionPendienteEstudianteId)
            .Select(r => new DashboardNovedadResponseDto
            {
                PropuestaId = r.VersionPropuesta.PropuestaId,
                TituloPropuesta = r.VersionPropuesta.Titulo,
                Tipo = "Pendiente de estudiante",
                Prioridad = "Media",
                Descripcion = "La propuesta está pendiente de respuesta del estudiante.",
                Fecha = r.FechaRevision
            })
            .ToListAsync();

        novedades.AddRange(cambiosAsignacion);
        novedades.AddRange(propuestasSinRevisor);
        novedades.AddRange(revisionesPendientesEstudiante);

        return novedades
            .OrderByDescending(n => n.Prioridad == "Alta")
            .ThenByDescending(n => n.Fecha)
            .ToList();
    }

    private async Task<List<DashboardRevisionResponseDto>> GetRevisionesAsync(
        int cicloAcademicoId)
    {
        return await _context.Revisiones
            .AsNoTracking()
            .Where(r =>
                r.VersionPropuesta.EsActual &&
                r.VersionPropuesta.Propuesta.CicloAcademicoId == cicloAcademicoId)
            .OrderByDescending(r => r.FechaRevision)
            .Select(r => new DashboardRevisionResponseDto
            {
                RevisionId = r.Id,
                PropuestaId = r.VersionPropuesta.PropuestaId,
                TituloPropuesta = r.VersionPropuesta.Titulo,
                NumeroVersion = r.VersionPropuesta.NumeroVersion,
                Revisor = r.Asignacion.Usuario.Persona.Nombres + " " +
                          r.Asignacion.Usuario.Persona.Apellidos,
                EstadoRevision = r.EstadoRevision.Nombre,
                FechaRevision = r.FechaRevision
            })
            .ToListAsync();
    }

    private async Task<List<DashboardRevisorResponseDto>> GetRevisoresAsync(
        int cicloAcademicoId)
    {
        var asignaciones = await _context.Asignaciones
            .AsNoTracking()
            .Where(a =>
                a.Propuesta.CicloAcademicoId == cicloAcademicoId &&
                a.FechaFinalizacion == null &&
                a.Usuario.UsuariosRoles.Any(ur =>
                    ur.RolId == RolRevisorId &&
                    ur.Activo))
            .Select(a => new
            {
                a.UsuarioId,
                NombreCompleto = a.Usuario.Persona.Nombres + " " +
                                 a.Usuario.Persona.Apellidos,
                EstadoRevisionId = a.Revisiones
                    .Where(r => r.VersionPropuesta.EsActual)
                    .Select(r => (int?)r.EstadoRevisionId)
                    .FirstOrDefault(),
                EsFinal = a.Revisiones
                    .Where(r => r.VersionPropuesta.EsActual)
                    .Select(r => (bool?)r.EstadoRevision.EsFinal)
                    .FirstOrDefault()
            })
            .ToListAsync();

        return asignaciones
            .GroupBy(a => new
            {
                a.UsuarioId,
                a.NombreCompleto
            })
            .Select(g => new DashboardRevisorResponseDto
            {
                UsuarioId = g.Key.UsuarioId,
                NombreCompleto = g.Key.NombreCompleto,
                TotalAsignaciones = g.Count(),

                RevisionesPendientes = g.Count(a =>
                    a.EstadoRevisionId == EstadoRevisionPendienteId),

                RevisionesEnProceso = g.Count(a =>
                    a.EstadoRevisionId == EstadoRevisionEnProcesoId),

                RevisionesPendientesEstudiante = g.Count(a =>
                    a.EstadoRevisionId == EstadoRevisionPendienteEstudianteId),

                RevisionesFinalizadas = g.Count(a =>
                    a.EsFinal == true)
            })
            .OrderByDescending(r => r.TotalAsignaciones)
            .ToList();
    }
}