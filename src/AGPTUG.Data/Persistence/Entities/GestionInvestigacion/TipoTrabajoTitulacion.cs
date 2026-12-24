namespace AGPTUG.Data.Persistence.Entities.GestionInvestigacion;

public class TipoTrabajoTitulacion
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public bool Activo { get; set; } = true;

    public ICollection<Persona> Personas { get; set; }
        = new List<Persona>();
}