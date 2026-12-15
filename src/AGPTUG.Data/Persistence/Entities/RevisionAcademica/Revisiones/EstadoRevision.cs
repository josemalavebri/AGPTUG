namespace AGPTUG.Data.Persistence.Entities.RevisionAcademica.Revisiones;

public class EstadoRevision
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public bool EsFinal { get; set; }

    public ICollection<Revision> Revisiones { get; set; }
        = new List<Revision>();
}