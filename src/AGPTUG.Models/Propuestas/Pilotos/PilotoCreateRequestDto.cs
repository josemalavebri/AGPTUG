using System.ComponentModel.DataAnnotations;

namespace AGPTUG.Models.Propuestas.Pilotos;

public class PilotoCreateRequestDto
{
    [Range(1, int.MaxValue)]
    public int VersionPropuestaId { get; set; }

}
