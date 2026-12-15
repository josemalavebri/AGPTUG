using System.ComponentModel.DataAnnotations;

namespace AGPTUG.Models.RevisionAcademica.Revisiones.Request;

public class RevisionQueryDto
{
    [Range(1, int.MaxValue)]
    public int? AsignacionId { get; set; }

    [Range(1, int.MaxValue)]
    public int? VersionPropuestaId { get; set; }

    [Range(1, int.MaxValue)]
    public int? EstadoRevisionId { get; set; }
}
