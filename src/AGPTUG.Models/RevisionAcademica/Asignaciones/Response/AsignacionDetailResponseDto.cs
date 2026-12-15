using AGPTUG.Models.RevisionAcademica.Revisiones.Response;

namespace AGPTUG.Models.RevisionAcademica.Asignaciones.Response;

public class AsignacionDetailResponseDto
{
    public int Id { get; set; }

    public int PropuestaId { get; set; }

    public string TituloPropuesta { get; set; } = string.Empty;

    public int UsuarioId { get; set; }

    public string Revisor { get; set; } = string.Empty;

    public int EstadoAsignacionId { get; set; }

    public string EstadoAsignacion { get; set; } = string.Empty;

    public DateTime FechaAsignacion { get; set; }

    public List<RevisionResponseDto> Revisiones { get; set; } = [];
}

