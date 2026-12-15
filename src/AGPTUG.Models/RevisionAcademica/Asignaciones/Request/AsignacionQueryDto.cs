using System.ComponentModel.DataAnnotations;

namespace AGPTUG.Models.RevisionAcademica.Asignaciones.Request;

public class AsignacionQueryDto
{
    [Range(1, int.MaxValue)]
    public int? UsuarioId { get; set; }

    [Range(1, int.MaxValue)]
    public int? EstadoAsignacionId { get; set; }

    [Range(1, int.MaxValue)]
    public int? CicloAcademicoId { get; set; }
}
