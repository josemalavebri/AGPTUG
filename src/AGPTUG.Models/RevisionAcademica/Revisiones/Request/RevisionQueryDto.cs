namespace AGPTUG.Models.RevisionAcademica.Revisiones.Request;

public class RevisionQueryDto
{
    public EOrderDirection Orden { get; set; } = EOrderDirection.Desc;
    public int? AsignacionId { get; set; }

    public int? VersionPropuestaId { get; set; }

    public int? EstadoRevisionId { get; set; }
}
