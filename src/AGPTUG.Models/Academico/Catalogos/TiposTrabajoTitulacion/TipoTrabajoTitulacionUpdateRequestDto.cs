using System.ComponentModel.DataAnnotations;

namespace AGPTUG.Models.Academico.Catalogos.TiposTrabajoTitulacion;

public class TipoTrabajoTitulacionUpdateRequestDto
{
    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;
}
