using System.ComponentModel.DataAnnotations;

namespace AGPTUG.Models.Revisiones.Revisiones.Request;

public class ObservacionCreateRequestDto
{
    [Range(1, int.MaxValue)]
    public int RevisionId { get; set; }

    [Required]
    [StringLength(4000, MinimumLength = 1)]
    public string Contenido { get; set; } = string.Empty;
}
