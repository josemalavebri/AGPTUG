namespace AGPTUG.Models.CiclosAcademicos.Response;

public class CicloAcademicoDetailResponseDto
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaFin { get; set; }

    public int Orden { get; set; }

    public EstadoCicloResponseDto Estado { get; set; } = null!;
}
