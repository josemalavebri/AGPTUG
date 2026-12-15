using System.ComponentModel.DataAnnotations;

namespace AGPTUG.Models.RevisionAcademica.Revisiones.Request;

public class RevisionCreateRequestDto
{
    [Range(1, int.MaxValue)]
    public int VersionPropuestaId { get; set; }

    [Range(1, int.MaxValue)]
    public int EstadoRevisionId { get; set; }

    [Required]
    [MaxLength(1000)]
    public string Observacion { get; set; } = string.Empty;
}