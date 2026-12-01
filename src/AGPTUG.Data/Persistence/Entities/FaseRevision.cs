namespace AGPTUG.Data.Persistence.Entities;

public class FaseRevision
{
    public int Id { get; set; }

    public int RevisionId { get; set; }
    public int FaseId { get; set; }

    public DateTime FechaInicio { get; set; }

    public Revision Revision { get; set; } = null!;
    public Fase Fase { get; set; } = null!;
}
