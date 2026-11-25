using AGPTUG.Models.Estudiante.Response;

namespace AGPTUG.Models.Propuesta.Response;

public sealed class PropuestaResponseDto
{
    public EstudianteResponseDto Estudiante1 { get; set; } = new();

    public EstudianteResponseDto Estudiante2 { get; set; } = new();

    public string LineaInvestigacion { get; set; } = string.Empty;

    public string SublineaInvestigacion { get; set; } = string.Empty;

    public string DocenteAuspiciante { get; set; } = string.Empty;

    public string Tema { get; set; } = string.Empty;

    public string PlanteamientoProblema { get; set; } = string.Empty;

    public string ObjetivoGeneral { get; set; } = string.Empty;

    public string ObjetivosEspecificos { get; set; } = string.Empty;

    public string AlcanceProyecto { get; set; } = string.Empty;

    public string Incluye { get; set; } = string.Empty;

    public string NoIncluye { get; set; } = string.Empty;
}