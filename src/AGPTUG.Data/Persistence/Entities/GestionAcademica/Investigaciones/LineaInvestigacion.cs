namespace AGPTUG.Data.Persistence.Entities.GestionAcademica.Investigaciones;

public class LineaInvestigacion
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    public bool Activo { get; set; } = true;

    public ICollection<SublineaInvestigacion> Sublineas { get; set; }
        = new List<SublineaInvestigacion>();
}
