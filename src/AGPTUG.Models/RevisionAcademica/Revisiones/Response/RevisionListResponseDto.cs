
namespace AGPTUG.Models.RevisionAcademica.Revisiones.Response;

public class RevisionListResponseDto
{
    public int Id { get; set; }
    public int AsignacionId { get; set; }
    public int PropuestaId { get; set; }
    public int VersionPropuestaId { get; set; }
    public int NumeroVersion { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public DateTime FechaAsignacion { get; set; }
    public string EstadoAsignacion { get; set; } = string.Empty;
    public string EstadoRevision { get; set; } = string.Empty;
    public List<RevisionEstudianteResponseDto> Estudiantes { get; set; } = [];
}
