namespace AGPTUG.Models.GestionInvestigacion.Investigaciones.Response;

public class LineaInvestigacionDetailResponseDto
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    public List<SublineaInvestigacionResponseDto> Sublineas { get; set; } = [];
}
