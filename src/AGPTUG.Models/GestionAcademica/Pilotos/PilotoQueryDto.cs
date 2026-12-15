using System.ComponentModel.DataAnnotations;

namespace AGPTUG.Models.GestionAcademica.Pilotos;

public class PilotoQueryDto
{
    [Range(1, int.MaxValue)]
    public int? CicloInicioId { get; set; }

    public bool? Activo { get; set; }

    [Range(1, int.MaxValue)]
    public int? CicloAcademicoId { get; set; }
}
