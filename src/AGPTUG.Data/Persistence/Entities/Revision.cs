namespace AGPTUG.Data.Persistence.Entities;

public class Revision
{
    public int AsignacionId { get; set; }
    public int EstadoRevisionId { get; set; }
    public string? Observacion { get; set; }

    public Asignacion Asignacion { get; set; } = null!;
    public EstadoRevision EstadoRevision { get; set; } = null!;

    public ICollection<FaseRevision> Fases { get; set; } = [];
}
