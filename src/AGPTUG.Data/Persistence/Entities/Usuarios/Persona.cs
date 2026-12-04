using AGPTUG.Data.Persistence.Entities.Usuarios;

namespace AGPTUG.Data.Persistence.Entities.Personas;

public class Persona
{
    public int Id { get; set; }

    public string Cedula { get; set; } = string.Empty;

    public string Nombres { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    public string CorreoInstitucional { get; set; } = string.Empty;

    public string CorreoPersonal { get; set; } = string.Empty;

    public string? Telefono { get; set; }

    public bool Activo { get; set; } = true;

    public int TipoTrabajoTitulacionId { get; set; }

    public TipoTrabajoTitulacion TipoTrabajoTitulacion { get; set; } = null!;

    public Usuario? Usuario { get; set; }
}