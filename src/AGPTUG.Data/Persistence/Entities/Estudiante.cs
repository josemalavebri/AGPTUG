namespace AGPTUG.Data.Persistence.Entities;

public class Estudiante
{
    public int Id { get; set; }

    public string Cedula { get; set; } = null!;
    public string Nombres { get; set; } = null!;
    public string Apellidos { get; set; } = null!;
    public string Correo { get; set; } = null!;
    public string Telefono { get; set; } = null!;

    public bool Activo { get; set; } = true;

    public ICollection<Propuesta> PropuestasComoEstudiante1 { get; set; } = [];
    public ICollection<Propuesta> PropuestasComoEstudiante2 { get; set; } = [];
}
