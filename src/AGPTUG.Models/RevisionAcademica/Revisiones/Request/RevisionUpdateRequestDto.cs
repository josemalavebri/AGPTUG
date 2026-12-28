namespace AGPTUG.Models.RevisionAcademica.Revisiones.Request;

public class RevisionUpdateRequestDto
{
    public int EstadoRevisionId { get; set; }

    public int? EstadoAsignacionId { get; set; }

    public string Observacion { get; set; } = string.Empty;
}
