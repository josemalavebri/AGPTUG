namespace AGPTUG.Models.RevisionAcademica.Revisiones.Response;

public class ObservacionResponseDto
{
    public int Id { get; set; }

    public int RevisionId { get; set; }

    public string Contenido { get; set; } = string.Empty;

    public DateTime Fecha { get; set; }
}
