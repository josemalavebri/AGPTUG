namespace AGPTUG.Data.Persistence.Entities;

public class Usuario
{
    public int Id { get; set; }
    public int LineaId { get; set; }

    public string Nombres { get; set; } = null!;
    public string Apellidos { get; set; } = null!;
    public string Cedula { get; set; } = null!;
    public string Correo { get; set; } = null!;
    public string Telefono { get; set; } = null!;
    public string ContrasenaHash { get; set; } = null!;

    public bool Activo { get; set; } = true;
    public DateTime FechaCreacion { get; set; }

    public Linea Linea { get; set; } = null!;

    public ICollection<UsuarioRol> Roles { get; set; } = [];
    public ICollection<Asignacion> Asignaciones { get; set; } = [];
}
