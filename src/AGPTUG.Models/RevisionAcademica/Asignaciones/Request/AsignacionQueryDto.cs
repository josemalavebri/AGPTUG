namespace AGPTUG.Models.RevisionAcademica.Asignaciones.Request;

public class AsignacionQueryDto
{
    public EOrderDirection Orden { get; set; } = EOrderDirection.Desc;
    public int? UsuarioId { get; set; }

    public int? EstadoAsignacionId { get; set; }

    public int? CicloAcademicoId { get; set; }
}
