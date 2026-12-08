namespace AGPTUG.Models.Dashboard.Academico;

public class DashboardRevisorResponseDto
{
    public int UsuarioId { get; set; }

    public string NombreCompleto { get; set; } = string.Empty;

    public int TotalAsignaciones { get; set; }

    public int RevisionesPendientes { get; set; }

    public int RevisionesEnProceso { get; set; }

    public int RevisionesPendientesEstudiante { get; set; }

    public int RevisionesFinalizadas { get; set; }
}