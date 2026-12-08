using AGPTUG.Models.Dashboard.Academico;

namespace AGPTUG.Models.Dashboard.Seguimiento;

public class SeguimientoGestionResponseDto
{
    public List<DashboardNovedadResponseDto> Novedades { get; set; } = [];

    public List<DashboardRevisionResponseDto> Revisiones { get; set; } = [];

    public List<DashboardRevisorResponseDto> Revisores { get; set; } = [];
}