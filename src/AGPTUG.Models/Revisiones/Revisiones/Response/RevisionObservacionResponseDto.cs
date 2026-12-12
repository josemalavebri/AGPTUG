namespace AGPTUG.Models.Revisiones.Revisiones.Response;

public class RevisionObservacionResponseDto
{
    public int Id { get; set; }

    public string Contenido { get; set; } = string.Empty;

    public DateTime FechaObservacion { get; set; }
}