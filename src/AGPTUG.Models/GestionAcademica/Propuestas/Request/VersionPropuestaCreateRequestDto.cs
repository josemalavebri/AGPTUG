using System.ComponentModel.DataAnnotations;

namespace AGPTUG.Models.GestionAcademica.Propuestas.Request;

public class VersionPropuestaCreateRequestDto
{
    [Range(1, int.MaxValue)]
    public int SublineaInvestigacionId { get; set; }

    [Required]
    [StringLength(250)]
    public string Titulo { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    public string ObjetivoGeneral { get; set; } = string.Empty;

    [Required]
    [StringLength(4000)]
    public string ObjetivosEspecificos { get; set; } = string.Empty;

    [Required]
    [StringLength(4000)]
    public string Alcance { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Documento { get; set; }
}
