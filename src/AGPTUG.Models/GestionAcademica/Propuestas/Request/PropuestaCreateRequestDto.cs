using System.ComponentModel.DataAnnotations;

namespace AGPTUG.Models.GestionAcademica.Propuestas.Request;

public class PropuestaCreateRequestDto
{
    [Required]
    [MinLength(1)]
    [MaxLength(2)]
    public List<int> EstudiantesIds { get; set; } = [];

    public bool EsPiloto { get; set; }

    public int? PropuestaPilotoAntecedenteId { get; set; }

    [Range(1, int.MaxValue)]
    public int SublineaInvestigacionId { get; set; }

    public bool TieneDocenteAuspiciante { get; set; }

    public string DocenteAuspicia { get; set; } = string.Empty;

    public bool EsProyectoFci { get; set; }

    public string? NombreFci { get; set; }

    [Required]
    [StringLength(250)]
    public string Titulo { get; set; } = string.Empty;

    [Required]
    public string ObjetivoGeneral { get; set; } = string.Empty;

    [Required]
    public string ObjetivosEspecificos { get; set; } = string.Empty;

    [Required]
    public string Alcance { get; set; } = string.Empty;

    public string? Documento { get; set; }
}
