namespace AGPTUG.Data.Persistence.Entities;

public class EstadoRevision
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;

    public ICollection<Revision> Revisiones { get; set; } = [];
}
