namespace AGPTUG.Models.RevisionAcademica.Revisiones.Request;

public class ObservacionCreateRequestDto
{
    public int RevisionId { get; set; }

    public string Contenido { get; set; } = string.Empty;
}
