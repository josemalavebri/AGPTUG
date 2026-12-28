namespace AGPTUG.Models.RevisionAcademica.Asignaciones.Request;

public class AsignacionQueryDto
{
    public int? UsuarioId { get; set; }

    public int? EstadoAsignacionId { get; set; }

    public int? CicloAcademicoId { get; set; }
}
