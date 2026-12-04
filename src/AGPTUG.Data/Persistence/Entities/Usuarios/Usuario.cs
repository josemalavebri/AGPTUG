using AGPTUG.Data.Persistence.Entities.Personas;
using AGPTUG.Data.Persistence.Entities.Revisiones;

namespace AGPTUG.Data.Persistence.Entities.Usuarios;

public class Usuario
{
    public int Id { get; set; }

    public int PersonaId { get; set; }

    public string ContrasenaHash { get; set; } = string.Empty;

    public bool Activo { get; set; } = true;

    public DateTime FechaCreacion { get; set; }

    public DateTime? UltimoAcceso { get; set; }

    public Persona Persona { get; set; } = null!;

    public ICollection<UsuarioRol> UsuariosRoles { get; set; }
        = new List<UsuarioRol>();

    public ICollection<Asignacion> Asignaciones { get; set; }
        = new List<Asignacion>();
}