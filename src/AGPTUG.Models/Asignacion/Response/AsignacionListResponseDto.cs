namespace AGPTUG.Models.Asignacion.Response;

public class AsignacionListResponseDto
{
    public int Id { get; set; }

    public int PropuestaId { get; set; }
    public string TituloPropuesta { get; set; } = null!;

    public int UsuarioId { get; set; }
    public string Revisor { get; set; } = null!;

    public int EstadoRevisionId { get; set; }
    public string EstadoRevision { get; set; } = null!;
    
    public int EstadoAsignacionId { get; set; }
    public string EstadoAsignacion { get; set; } = null!;
}
