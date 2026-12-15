namespace AGPTUG.Models.RevisionAcademica.Revisiones.Response;

public class RevisionHistorialResponseDto
{
    public int Id { get; set; }

    public int VersionPropuestaId { get; set; }

    public int NumeroVersion { get; set; }

    public int EstadoRevisionId { get; set; }

    public string EstadoRevision { get; set; } = string.Empty;

    public DateTime FechaRevision { get; set; }

    public List<RevisionObservacionResponseDto> Observaciones { get; set; } = [];
}