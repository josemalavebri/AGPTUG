namespace AGPTUG.Data.Persistence.Entities.GestionInvestigacion;

public class LineaInvestigacion
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public required string Descripcion { get; set; }

    public bool Activo { get; set; } = true;

    public ICollection<SublineaInvestigacion> Sublineas { get; set; }
        = new List<SublineaInvestigacion>();
}
