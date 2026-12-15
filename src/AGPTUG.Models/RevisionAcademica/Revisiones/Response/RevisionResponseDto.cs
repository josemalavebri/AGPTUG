namespace AGPTUG.Models.RevisionAcademica.Revisiones.Response;

public class RevisionResponseDto
{
    public int Id { get; set; }

    public int VersionPropuestaId { get; set; }

    public int NumeroVersion { get; set; }

    public int AsignacionId { get; set; }

    public int EstadoRevisionId { get; set; }

    public string EstadoRevision { get; set; } = string.Empty;

    public DateTime Fecha { get; set; }

    public List<ObservacionResponseDto> Observaciones { get; set; } = [];
}
