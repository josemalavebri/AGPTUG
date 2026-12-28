namespace AGPTUG.Models.GestionAcademica.Propuestas.Request;

public class VersionPropuestaCreateRequestDto
{
    public int SublineaInvestigacionId { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string ObjetivoGeneral { get; set; } = string.Empty;

    public string ObjetivosEspecificos { get; set; } = string.Empty;

    public string Alcance { get; set; } = string.Empty;

    public string? Documento { get; set; }
}
