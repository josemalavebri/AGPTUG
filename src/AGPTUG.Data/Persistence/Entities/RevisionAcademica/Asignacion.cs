namespace AGPTUG.Data.Persistence.Entities.RevisionAcademica;

public class Asignacion
{
    public int Id { get; set; }

    public int PropuestaId { get; set; }

    public int UsuarioId { get; set; }

    public int EstadoAsignacionId { get; set; }

    public bool Activo { get; set; } = true;

    public DateTime FechaAsignacion { get; set; }

    public DateTime? FechaFinalizacion { get; set; }

    public Propuesta Propuesta { get; set; } = null!;

    public Usuario Usuario { get; set; } = null!;

    public EstadoAsignacion EstadoAsignacion { get; set; } = null!;

    public ICollection<Revision> Revisiones { get; set; }
        = new List<Revision>();
}
