
namespace AGPTUG.Models.Academico.CiclosAcademicos;

public class CicloAcademicoQueryDto
{
    public string? Nombre { get; set; }

    public int? EstadoCicloId { get; set; }

    public DateOnly? FechaInicioDesde { get; set; }

    public DateOnly? FechaInicioHasta { get; set; }
}
