namespace AGPTUG.Models.GestionInvestigacion.Investigaciones.Request;

public class SublineaInvestigacionCreateRequestDto
{
    public string Nombre { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public int LineaInvestigacionId { get; set; }
}
