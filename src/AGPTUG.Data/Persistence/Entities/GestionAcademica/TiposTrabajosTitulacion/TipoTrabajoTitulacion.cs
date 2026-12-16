namespace AGPTUG.Data.Persistence.Entities.GestionAcademica.TiposTrabajosTitulacion;

public class TipoTrabajoTitulacion
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public bool Activo { get; set; } = true;

    public ICollection<Persona> Personas { get; set; }
        = new List<Persona>();

    public ICollection<Estudiante> Estudiantes { get; set; }
        = new List<Estudiante>();
}