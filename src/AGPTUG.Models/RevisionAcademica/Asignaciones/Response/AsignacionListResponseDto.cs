namespace AGPTUG.Models.RevisionAcademica.Asignaciones.Response;

public class AsignacionListResponseDto
{
    public int Id { get; set; }

    public int PropuestaId { get; set; }

    public string TituloPropuesta { get; set; } = string.Empty;

    public int UsuarioId { get; set; }

    public string Revisor { get; set; } = string.Empty;

    public int EstadoAsignacionId { get; set; }

    public string EstadoAsignacion { get; set; } = string.Empty;

    public DateTime FechaAsignacion { get; set; }
}

