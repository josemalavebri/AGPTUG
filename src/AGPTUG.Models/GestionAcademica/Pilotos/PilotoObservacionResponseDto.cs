namespace AGPTUG.Models.GestionAcademica.Pilotos;

public class PilotoObservacionResponseDto
{
    public int Id { get; set; }

    public string Contenido { get; set; } = string.Empty;

    public DateTime FechaObservacion { get; set; }
}