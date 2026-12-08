namespace AGPTUG.Models.Dashboard.Academico;

public class DashboardResponseDto
{
    public DashboardCicloResponseDto CicloAcademico { get; set; } = new();

    public DashboardResumenResponseDto Resumen { get; set; } = new();

    public List<DashboardNovedadResponseDto> Novedades { get; set; } = [];

    public List<DashboardRevisionResponseDto> Revisiones { get; set; } = [];

    public List<DashboardRevisorResponseDto> Revisores { get; set; } = [];
}