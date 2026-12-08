namespace AGPTUG.Models.Dashboard.Academico;

public class DashboardNovedadResponseDto
{
    public int PropuestaId { get; set; }

    public string TituloPropuesta { get; set; } = string.Empty;

    public string Tipo { get; set; } = string.Empty;

    public string Prioridad { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public DateTime Fecha { get; set; }
}