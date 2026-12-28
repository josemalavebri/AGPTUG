namespace AGPTUG.Models.GestionInvestigacion.Investigaciones.Request;

public class SublineaInvestigacionUpdateRequestDto
{
    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    public int LineaInvestigacionId { get; set; }
}
