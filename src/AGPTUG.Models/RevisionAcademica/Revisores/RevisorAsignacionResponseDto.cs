
namespace AGPTUG.Models.RevisionAcademica.Revisores;

public class RevisorAsignacionResponseDto
{
    public int AsignacionId { get; set; }

    public int PropuestaId { get; set; }

    public string TituloPropuesta { get; set; } = string.Empty;

    public int? NumeroVersion { get; set; }

    public string EstadoRevision { get; set; } = string.Empty;

    public DateTime FechaAsignacion { get; set; }
}
