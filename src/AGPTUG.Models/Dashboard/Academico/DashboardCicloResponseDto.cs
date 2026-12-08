namespace AGPTUG.Models.Dashboard.Academico;

public class DashboardCicloResponseDto
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaFin { get; set; }
}