namespace AGPTUG.Models.Propuesta.Response;

public class PropuestaDetailResponseDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = null!;
    public string ObjetivoGeneral { get; set; } = null!;
    public string ObjetivosEspecificos { get; set; } = null!;
    public string Alcance { get; set; } = null!;
    public string Documento { get; set; } = null!;

    public PropuestaEstudianteResponseDto Estudiante1 { get; set; } = null!;
    public PropuestaEstudianteResponseDto? Estudiante2 { get; set; }

    public PropuestaAsignacionResponseDto? Asignacion { get; set; }
}
