using System.ComponentModel.DataAnnotations;

namespace AGPTUG.Models.Catalogos.TiposTrabajoTitulacion.Request;

public class TipoTrabajoTitulacionUpdateRequestDto
{
    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;
}
