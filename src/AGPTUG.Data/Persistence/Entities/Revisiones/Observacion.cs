namespace AGPTUG.Data.Persistence.Entities.Revisiones;

public class Observacion
{
    public int Id { get; set; }

    public int RevisionId { get; set; }

    public string Contenido { get; set; } = string.Empty;

    public DateTime Fecha { get; set; }

    public Revision Revision { get; set; } = null!;
}
