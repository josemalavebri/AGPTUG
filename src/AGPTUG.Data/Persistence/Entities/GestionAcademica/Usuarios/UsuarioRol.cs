namespace AGPTUG.Data.Persistence.Entities.GestionAcademica.Usuarios;

public class UsuarioRol
{
    public int UsuarioId { get; set; }

    public int RolId { get; set; }
    public bool Activo { get; set; }
    public DateTime FechaAsignacion { get; set; }

    public DateTime? FechaDesactivacion { get; set; }

    public Usuario Usuario { get; set; } = null!;

    public Rol Rol { get; set; } = null!;
}
