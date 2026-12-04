using System.ComponentModel.DataAnnotations;

namespace AGPTUG.Models.DTOs.Revisiones.Request;

public class RevisionCreateRequestDto
{
    [Required]
    [Range(1, int.MaxValue)]
    public int VersionPropuestaId { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int AsignacionId { get; set; }
}