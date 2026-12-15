namespace AGPTUG.Models.GestionAcademica.Pilotos;

public class PilotoCicloVigenciaResponseDto
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaFin { get; set; }

    public bool EsCicloVigente { get; set; }
}