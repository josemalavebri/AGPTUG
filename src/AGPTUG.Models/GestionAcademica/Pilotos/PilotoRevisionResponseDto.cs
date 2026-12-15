namespace AGPTUG.Models.GestionAcademica.Pilotos;

public class PilotoRevisionResponseDto
{
    public int Id { get; set; }

    public int AsignacionId { get; set; }

    public int EstadoRevisionId { get; set; }

    public string EstadoRevision { get; set; } = string.Empty;

    public bool EsFinal { get; set; }

    public DateTime FechaRevision { get; set; }

    public string Revisor { get; set; } = string.Empty;

    public List<PilotoObservacionResponseDto> Observaciones { get; set; } = [];
}