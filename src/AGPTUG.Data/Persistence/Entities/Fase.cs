namespace AGPTUG.Data.Persistence.Entities;

public class Fase
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;

    public ICollection<FaseRevision> Revisiones { get; set; } = [];
}
