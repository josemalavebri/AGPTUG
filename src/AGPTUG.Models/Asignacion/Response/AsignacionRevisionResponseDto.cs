namespace AGPTUG.Models.Asignacion.Response;

public class AsignacionRevisionResponseDto
{
    public int EstadoRevisionId { get; set; }
    public string EstadoRevision { get; set; } = null!;
    public string? Observacion { get; set; }
}
