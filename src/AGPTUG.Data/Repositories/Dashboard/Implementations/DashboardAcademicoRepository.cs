using AGPTUG.Data.Repositories.Academico.Interfaces;
using AGPTUG.Data.Repositories.Dashboard.Interfaces;
using AGPTUG.Data.Repositories.Estudiantes.Interfaces;
using AGPTUG.Data.Repositories.Investigacion.Interfaces;
using AGPTUG.Data.Repositories.Propuestas.Interfaces;
using AGPTUG.Data.Repositories.Revisiones.Interfaces;
using AGPTUG.Data.Repositories.Revisores.Interfaces;
using AGPTUG.Data.Repositories.Usuarios.Interfaces;
using AGPTUG.Models.Dashboard.Academico;

namespace AGPTUG.Data.Repositories.Dashboard.Implementations;

public class DashboardAcademicoRepository : IDashboardAcademicoRepository
{
    private const int EstadoCicloVigenteId = 1;
    private const int EstadoAsignacionPendienteId = 1;
    private const int EstadoAsignacionCambioId = 3;
    private const int EstadoRevisionPendienteId = 1;
    private const int EstadoRevisionEnProcesoId = 2;
    private const int EstadoRevisionPendienteEstudianteId = 4;

    private readonly AGPTUGDbContext _context;

    public DashboardAcademicoRepository(AGPTUGDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardAcademicoResponseDto> GetDashboardAcademicoAsync()
    {
        var ciclo = await GetCicloVigenteAsync();

        if (ciclo == null)
        {
            return new DashboardAcademicoResponseDto();
        }

        var resumen = await GetResumenAsync(ciclo.Id);

        return new DashboardAcademicoResponseDto
        {
            CicloAcademico = ciclo,
            Resumen = resumen
        };
    }

    private async Task<DashboardCicloResponseDto?> GetCicloVigenteAsync()
    {
        return await _context.CiclosAcademicos
            .AsNoTracking()
            .Where(c => c.EstadoCicloId == EstadoCicloVigenteId)
            .Select(c => new DashboardCicloResponseDto
            {
                Id = c.Id,
                Nombre = c.Nombre,
                FechaInicio = c.FechaInicio,
                FechaFin = c.FechaFin
            })
            .FirstOrDefaultAsync();
    }

    private async Task<DashboardResumenResponseDto> GetResumenAsync(
        int cicloAcademicoId)
    {
        var propuestas = _context.Propuestas
            .AsNoTracking()
            .Where(p => p.CicloAcademicoId == cicloAcademicoId);

        var asignaciones = _context.Asignaciones
            .AsNoTracking()
            .Where(a =>
                a.Propuesta.CicloAcademicoId == cicloAcademicoId &&
                a.FechaFinalizacion == null);

        var revisiones = _context.Revisiones
            .AsNoTracking()
            .Where(r =>
                r.VersionPropuesta.EsActual &&
                r.VersionPropuesta.Propuesta.CicloAcademicoId == cicloAcademicoId);

        var ciclo = await _context.CiclosAcademicos
            .AsNoTracking()
            .Where(c => c.Id == cicloAcademicoId)
            .Select(c => new
            {
                c.FechaInicio
            })
            .FirstAsync();

        var ciclosVigencia = await _context.CiclosAcademicos
            .AsNoTracking()
            .Where(c => c.FechaInicio <= ciclo.FechaInicio)
            .OrderByDescending(c => c.FechaInicio)
            .ThenByDescending(c => c.Id)
            .Take(3)
            .Select(c => new
            {
                c.Id,
                c.FechaInicio
            })
            .ToListAsync();

        var ciclosVigenciaIds = ciclosVigencia
            .Select(c => c.Id)
            .ToList();

        var pilotosDisponibles = _context.Pilotos
            .AsNoTracking()
            .Where(p =>
                ciclosVigenciaIds.Contains(p.CicloInicioId) &&
                !p.PropuestasDerivadas.Any());

        var cicloVencimiento = ciclosVigencia.Count == 3
            ? ciclosVigencia[2]
            : null;

        var pilotosVencidos = _context.Pilotos
            .AsNoTracking()
            .Where(p =>
                p.CicloInicio.FechaInicio <= ciclo.FechaInicio &&
                !p.PropuestasDerivadas.Any());

        return new DashboardResumenResponseDto
        {
            // Propuestas
            TotalPropuestas = await propuestas.CountAsync(),

            PropuestasSinRevisor = await propuestas.CountAsync(p =>
                !p.Asignaciones.Any(a =>
                    a.FechaFinalizacion == null)),

            // Asignaciones
            AsignacionesPendientes = await asignaciones.CountAsync(a =>
                a.EstadoAsignacionId == EstadoAsignacionPendienteId),

            AsignacionesConCambioSolicitado = await asignaciones.CountAsync(a =>
                a.EstadoAsignacionId == EstadoAsignacionCambioId),

            // Revisiones
            RevisionesPendientes = await revisiones.CountAsync(r =>
                r.EstadoRevisionId == EstadoRevisionPendienteId),

            RevisionesEnProceso = await revisiones.CountAsync(r =>
                r.EstadoRevisionId == EstadoRevisionEnProcesoId),

            RevisionesPendientesEstudiante = await revisiones.CountAsync(r =>
                r.EstadoRevisionId == EstadoRevisionPendienteEstudianteId),

            RevisionesFinalizadas = await revisiones.CountAsync(r =>
                r.EstadoRevision.EsFinal),

            // Pilotos
            PilotosDisponiblesParaConversion =
                await pilotosDisponibles.CountAsync(),

            PilotosPorVencer = cicloVencimiento != null
                ? await pilotosDisponibles.CountAsync(p =>
                    p.CicloInicioId == cicloVencimiento.Id)
                : 0,

            PilotosConvertidosEsteCiclo = await propuestas.CountAsync(p =>
                p.PilotoId != null),

            PilotosVencidos = cicloVencimiento != null
                ? await pilotosVencidos.CountAsync(p =>
                    p.CicloInicio.FechaInicio < cicloVencimiento.FechaInicio)
                : 0
        };
    }
}