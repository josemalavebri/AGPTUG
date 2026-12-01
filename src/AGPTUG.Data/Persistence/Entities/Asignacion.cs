namespace AGPTUG.Data.Persistence.Entities;

public class Asignacion
{
    public int Id { get; set; }

    public int PropuestaId { get; set; }
    public int UsuarioId { get; set; }

    public Propuesta Propuesta { get; set; } = null!;
    public Usuario Usuario { get; set; } = null!;

    public Revision Revision { get; set; } = null!;
}
