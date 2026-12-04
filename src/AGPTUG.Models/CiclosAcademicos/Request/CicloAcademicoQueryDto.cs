namespace AGPTUG.Models.CiclosAcademicos.Request;

public class CicloAcademicoQueryDto
{
    public string? Nombre { get; set; }

    public int? EstadoCicloId { get; set; }

    public int? Orden { get; set; }

    public DateOnly? FechaInicioDesde { get; set; }

    public DateOnly? FechaInicioHasta { get; set; }
}
