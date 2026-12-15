namespace AGPTUG.Models.RevisionAcademica.Revisiones.Response;

public class RevisionAsignacionDetailResponseDto
{
    public int Id { get; set; }

    public int UsuarioId { get; set; }

    public string Revisor { get; set; } = string.Empty;

    public int EstadoAsignacionId { get; set; }

    public string EstadoAsignacion { get; set; } = string.Empty;

    public DateTime FechaAsignacion { get; set; }

    public DateTime? FechaFinalizacion { get; set; }
}