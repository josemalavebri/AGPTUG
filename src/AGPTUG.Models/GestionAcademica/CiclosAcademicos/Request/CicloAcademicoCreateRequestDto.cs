
namespace AGPTUG.Models.GestionAcademica.CiclosAcademicos.Request;

public class CicloAcademicoCreateRequestDto
{
    public string Nombre { get; set; } = string.Empty;

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaFin { get; set; }

    public int EstadoCicloId { get; set; }
}
