namespace AGPTUG.Models.RevisionAcademica.Revisiones.Request;

public class RevisionCreateRequestDto
{
    public int VersionPropuestaId { get; set; }

    public int EstadoRevisionId { get; set; }

    public string Observacion { get; set; } = string.Empty;
}