namespace AGPTUG.Models.Revision.Response;

public class RevisionDetailResponseDto
{
    public int AsignacionId { get; set; }

    public int EstadoRevisionId { get; set; }
    public string EstadoRevision { get; set; } = null!;

    public string? Observacion { get; set; }

    public List<RevisionFaseResponseDto> Fases { get; set; } = [];
}
