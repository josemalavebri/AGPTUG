using System.ComponentModel.DataAnnotations;

namespace AGPTUG.Models.GestionInvestigacion.Investigaciones.Request;

public class LineaInvestigacionCreateRequestDto
{
    [Required]
    [StringLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Descripcion { get; set; }
}
