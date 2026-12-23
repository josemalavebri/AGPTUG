using System.ComponentModel.DataAnnotations;

namespace AGPTUG.Models.GestionInvestigacion.AreasConocimiento.Request;

public class AreaConocimientoUpdateRequestDto
{
    [Required]
    [StringLength(150)]
    public string Nombre { get; set; } = string.Empty;
}
