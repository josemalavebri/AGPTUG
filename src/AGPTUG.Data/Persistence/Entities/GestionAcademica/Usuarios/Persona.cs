namespace AGPTUG.Data.Persistence.Entities.GestionAcademica.Usuarios;

public class Persona
{
    public int Id { get; set; }

    public string Cedula { get; set; } = null!;

    public string Nombres { get; set; } = null!;

    public string Apellidos { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public string Telefono { get; set; } = null!;

    public bool Activo { get; set; } = true;

    public int? TipoTrabajoTitulacionId { get; set; }

    public int? CarreraId { get; set; }

    public TipoTrabajoTitulacion? TipoTrabajoTitulacion { get; set; } = null!;

    public Usuario? Usuario { get; set; }

    public Carrera? Carrera { get; set; }
}
