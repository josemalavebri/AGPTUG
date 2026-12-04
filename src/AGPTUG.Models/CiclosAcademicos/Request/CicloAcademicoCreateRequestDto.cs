using System.ComponentModel.DataAnnotations;

namespace AGPTUG.Models.CiclosAcademicos.Request;

public class CicloAcademicoCreateRequestDto
{
    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    public DateOnly FechaInicio { get; set; }

    [Required]
    public DateOnly FechaFin { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int Orden { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int EstadoCicloId { get; set; }
}
