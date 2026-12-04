namespace AGPTUG.Data.Persistence.Entities.Investigacion;

public class SublineaInvestigacion
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    public bool Activo { get; set; } = true;

    public int LineaInvestigacionId { get; set; }

    public LineaInvestigacion LineaInvestigacion { get; set; } = null!;

    public ICollection<Propuestas.VersionPropuesta> VersionesPropuesta { get; set; }
        = new List<Propuestas.VersionPropuesta>();
}
