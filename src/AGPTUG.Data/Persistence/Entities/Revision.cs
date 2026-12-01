namespace AGPTUG.Data.Persistence.Entities;

public class Revision
{
    public int AsignacionId { get; set; }

    public string Estado { get; set; } = "Pendiente";
    public string? Observacion { get; set; }

    public Asignacion Asignacion { get; set; } = null!;

    public ICollection<FaseRevision> Fases { get; set; } = [];
}
