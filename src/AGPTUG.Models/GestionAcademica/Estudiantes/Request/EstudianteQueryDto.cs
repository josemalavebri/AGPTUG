namespace AGPTUG.Models.GestionAcademica.Estudiantes.Request;

public class EstudianteQueryDto
{
    public EOrderDirection Orden { get; set; } = EOrderDirection.Desc;
    public string? Buscar { get; set; }

    public bool? Activo { get; set; }
}
