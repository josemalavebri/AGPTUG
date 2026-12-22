namespace AGPTUG.Data.Persistence.Entities.RevisionAcademica.Revisiones;

public class EstadoAsignacion
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public ICollection<Asignacion> Asignaciones { get; set; }
        = new List<Asignacion>();
}
    