
namespace AGPTUG.Data.Persistence.Entities;

public class Rol
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;

    public ICollection<UsuarioRol> Usuarios { get; set; } = [];
}
