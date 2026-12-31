namespace AGPTUG.Models.GestionAcademica.Propuestas.Request;

public class PropuestaQueryDto
{
    public EOrderDirection Orden { get; set; } = EOrderDirection.Desc;
    public int? CicloAcademicoId { get; set; }
    public int? EstudianteId { get; set; }
    public int? PropuestaPilotoAntecedenteId { get; set; }

    public bool? Vigente { get; set; }

    public DateTime? FechaDesde { get; set; }
    public DateTime? FechaHasta { get; set; }

    public string? Buscar { get; set; }
}
