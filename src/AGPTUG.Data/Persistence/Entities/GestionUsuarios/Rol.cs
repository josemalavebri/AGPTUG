namespace AGPTUG.Data.Persistence.Entities.GestionAcademica.Usuarios;

public class Rol
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public bool Activo { get; set; } = true;

    public ICollection<UsuarioRol> UsuariosRoles { get; set; }
        = new List<UsuarioRol>();
}
