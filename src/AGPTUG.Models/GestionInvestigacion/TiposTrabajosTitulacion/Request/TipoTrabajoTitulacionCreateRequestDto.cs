using System.ComponentModel.DataAnnotations;

namespace AGPTUG.Models.GestionInvestigacion.TiposTrabajosTitulacion.Request;

public class TipoTrabajoTitulacionCreateRequestDto
{
    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;
}
