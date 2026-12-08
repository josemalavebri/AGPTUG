namespace AGPTUG.Models.Dashboard.Academico;

public class DashboardRevisionResponseDto
{
    public int RevisionId { get; set; }

    public int PropuestaId { get; set; }

    public string TituloPropuesta { get; set; } = string.Empty;

    public int NumeroVersion { get; set; }

    public string Revisor { get; set; } = string.Empty;

    public string EstadoRevision { get; set; } = string.Empty;

    public DateTime FechaRevision { get; set; }
}
