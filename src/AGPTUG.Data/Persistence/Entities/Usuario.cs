
namespace AGPTUG.Data.Persistence.Entities;

public class Usuario
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string Correo { get; set; } = null!;
    public string ContrasenaHash { get; set; } = null!;

    public ICollection<UsuarioRol> Roles { get; set; } = [];
}
