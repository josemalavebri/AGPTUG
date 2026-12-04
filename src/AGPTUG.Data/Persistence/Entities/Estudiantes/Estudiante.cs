namespace AGPTUG.Data.Persistence.Entities.Estudiantes;

public class Estudiante
{
    public int Id { get; set; }

    public string Cedula { get; set; } = string.Empty;

    public string Nombres { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;

    public string? Telefono { get; set; }

    public bool Activo { get; set; } = true;

    public ICollection<Propuestas.ParticipacionPropuesta> Participaciones { get; set; }
        = new List<Propuestas.ParticipacionPropuesta>();
}
