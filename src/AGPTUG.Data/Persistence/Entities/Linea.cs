namespace AGPTUG.Data.Persistence.Entities;

public class Linea
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;

    public ICollection<Usuario> Usuarios { get; set; } = [];
}
