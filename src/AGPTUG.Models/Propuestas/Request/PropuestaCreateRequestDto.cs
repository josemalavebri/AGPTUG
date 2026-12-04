using System.ComponentModel.DataAnnotations;

namespace AGPTUG.Models.Propuestas.Request;

public class PropuestaCreateRequestDto
{
    public int? PilotoId { get; set; }

    [Range(1, int.MaxValue)]
    public int SublineaInvestigacionId { get; set; }

    [Required]
    [MinLength(1)]
    [MaxLength(2)]
    public List<int> EstudiantesIds { get; set; } = [];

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
