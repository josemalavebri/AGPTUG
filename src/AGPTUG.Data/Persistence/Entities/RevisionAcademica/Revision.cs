
namespace AGPTUG.Data.Persistence.Entities.RevisionAcademica;

public class Revision
{
    public int Id { get; set; }

    public int VersionPropuestaId { get; set; }

    public int AsignacionId { get; set; }

    public int EstadoRevisionId { get; set; }

    public bool Activo { get; set; } = true;

    public DateTime FechaRevision { get; set; }

    public VersionPropuesta VersionPropuesta { get; set; } = null!;

    public Asignacion Asignacion { get; set; } = null!;

    public EstadoRevision EstadoRevision { get; set; } = null!;

    public ICollection<Observacion> Observaciones { get; set; }
        = new List<Observacion>();
}
