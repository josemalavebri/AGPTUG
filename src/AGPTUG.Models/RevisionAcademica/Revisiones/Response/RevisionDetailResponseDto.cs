namespace AGPTUG.Models.RevisionAcademica.Revisiones.Response;

public class RevisionDetailResponseDto
{
    public RevisionAsignacionDetailResponseDto Asignacion { get; set; } = new();

    public RevisionPropuestaDetailResponseDto Propuesta { get; set; } = new();

    public List<RevisionVersionDetailResponseDto> Versiones { get; set; } = [];

    public List<RevisionHistorialResponseDto> Historial { get; set; } = [];
}