
namespace AGPTUG.Models.GestionAcademica.CiclosAcademicos.Request;

public class CicloAcademicoQueryDto
{
    public EOrderDirection Orden { get; set; } = EOrderDirection.Desc;
    public string? Nombre { get; set; }

    public int? EstadoCicloId { get; set; }

    public DateOnly? FechaInicioDesde { get; set; }

    public DateOnly? FechaInicioHasta { get; set; }
}
