namespace AGPTUG.Models.Dashboard;

public class DashboardResumenResponseDto
{
    public int TotalPropuestas { get; set; }

    public int PropuestasSinRevisor { get; set; }

    public int AsignacionesPendientes { get; set; }

    public int AsignacionesConCambioSolicitado { get; set; }

    public int RevisionesPendientes { get; set; }

    public int RevisionesEnProceso { get; set; }

    public int RevisionesPendientesEstudiante { get; set; }

    public int RevisionesFinalizadas { get; set; }

    public int PilotosActivos { get; set; }

    public int PilotosPorVencer { get; set; }
}