using System.ComponentModel.DataAnnotations;

namespace AGPTUG.Models.Academico.Catalogos.TiposTrabajoTitulacion;

public class TipoTrabajoTitulacionCreateRequestDto
{
    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;
}
