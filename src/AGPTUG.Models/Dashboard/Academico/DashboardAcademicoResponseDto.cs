namespace AGPTUG.Models.Dashboard.Academico;

public class DashboardAcademicoResponseDto
{
    public DashboardCicloResponseDto CicloAcademico { get; set; } = new();

    public DashboardResumenResponseDto Resumen { get; set; } = new();
}