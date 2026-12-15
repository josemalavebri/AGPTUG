namespace AGPTUG.Models.GestionAcademica.Investigaciones.Response;

public class LineaInvestigacionListResponseDto
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public int TotalSublineas { get; set; }
}
