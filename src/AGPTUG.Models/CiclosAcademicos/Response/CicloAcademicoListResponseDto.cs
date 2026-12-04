namespace AGPTUG.Models.CiclosAcademicos.Response;

public class CicloAcademicoListResponseDto
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaFin { get; set; }

    public int Orden { get; set; }

    public string EstadoCiclo { get; set; } = string.Empty;
}
