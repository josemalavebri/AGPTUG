namespace AGPTUG.Models.Dashboard.Academico;

public class DashboardResumenResponseDto
{
    // Propuestas
    public int TotalPropuestas { get; set; }

    // Asignaciones
    public int PropuestasSinRevisor { get; set; }
    public int AsignacionesPendientes { get; set; }
    public int AsignacionesConCambioSolicitado { get; set; }

    // Revisiones
    public int RevisionesPendientes { get; set; }
    public int RevisionesEnProceso { get; set; }
    public int RevisionesPendientesEstudiante { get; set; }
    public int RevisionesFinalizadas { get; set; }

    // Pilotos
    public int PilotosDisponiblesParaConversion { get; set; }
    public int PilotosPorVencer { get; set; }
    public int PilotosConvertidosEsteCiclo { get; set; }
    public int PilotosVencidos { get; set; }
}