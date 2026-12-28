namespace AGPTUG.Data.Persistence.Entities.GestionUsuarios;

public class Persona
{
    public int Id { get; set; }

    public string Cedula { get; set; } = null!;

    public string Nombres { get; set; } = null!;

    public string Apellidos { get; set; } = null!;

    public string CorreoPersonal { get; set; } = null!;
    public string? CorreoInstitucional { get; set; }

    public string Telefono { get; set; } = null!;

    public bool Activo { get; set; } = true;

    public int CarreraId { get; set; }

    public Usuario? Usuario { get; set; }
    public Estudiante? Estudiante { get; set; }
    public Carrera Carrera { get; set; } = null!;
    public PerfilDocente? PerfilDocente { get; set; }
}
