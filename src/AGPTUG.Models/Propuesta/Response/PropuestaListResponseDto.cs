namespace AGPTUG.Models.Propuesta.Response;

public class PropuestaListResponseDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = null!;
    public string FechaRegistro { get; set; } = null!;
    public int? EstadoAsignacionId { get; set; }
    public string? EstadoAsignacion { get; set; } = null!;

    public PropuestaEstudianteResponseDto Estudiante1 { get; set; } = null!;
    public PropuestaEstudianteResponseDto? Estudiante2 { get; set; }
}
