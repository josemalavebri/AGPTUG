using System.ComponentModel.DataAnnotations;

namespace AGPTUG.Models.GestionInvestigacion.Investigaciones.Request;

public class SublineaInvestigacionCreateRequestDto
{
    [Required]
    [StringLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Descripcion { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int LineaInvestigacionId { get; set; }
}
