namespace AGPTUG.Data.Persistence.Entities.Usuarios;

public class Rol
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public ICollection<UsuarioRol> UsuariosRoles { get; set; }
        = new List<UsuarioRol>();
}
