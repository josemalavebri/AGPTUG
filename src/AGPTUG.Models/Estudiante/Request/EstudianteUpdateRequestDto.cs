namespace AGPTUG.Models.Estudiante.Request;

public class EstudianteUpdateRequestDto
{
    public string Cedula { get; set; } = null!;
    public string Nombres { get; set; } = null!;
    public string Apellidos { get; set; } = null!;
    public string Correo { get; set; } = null!;
    public string Telefono { get; set; } = null!;
}
