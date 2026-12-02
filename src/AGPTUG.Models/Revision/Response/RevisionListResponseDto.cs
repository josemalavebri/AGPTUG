namespace AGPTUG.Models.Revision.Response;

public class RevisionListResponseDto
{
    public int AsignacionId { get; set; }

    public int PropuestaId { get; set; }
    public string TituloPropuesta { get; set; } = null!;

    public int EstadoRevisionId { get; set; }
    public string EstadoRevision { get; set; } = null!;

    public string? Observacion { get; set; }
}
