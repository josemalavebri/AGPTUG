using System.ComponentModel.DataAnnotations;

namespace AGPTUG.Models.Revisiones.Request;

public class RevisionUpdateRequestDto
{
    [Range(1, int.MaxValue)]
    public int EstadoRevisionId { get; set; }
}
