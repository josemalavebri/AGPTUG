namespace AGPTUG.Data.Persistence.Entities.GestionAcademica;

public class Estudiante
{
    public int Id { get; set; }

    public string Cedula { get; set; } = string.Empty;

    public string Nombres { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;

    public string Telefono { get; set; } = string.Empty;

    public bool Activo { get; set; } = true;

    public int CarreraId { get; set; }

    public Carrera Carrera { get; set; } = null!;
    public ICollection<ParticipacionPropuesta> Participaciones { get; set; }
        = new List<ParticipacionPropuesta>();
}
