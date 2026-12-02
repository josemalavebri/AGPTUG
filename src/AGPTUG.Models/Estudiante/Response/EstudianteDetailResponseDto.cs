namespace AGPTUG.Models.Estudiante.Response;

public class EstudianteDetailResponseDto
{
    public int Id { get; set; }
    public string Cedula { get; set; } = null!;
    public string Nombres { get; set; } = null!;
    public string Apellidos { get; set; } = null!;
    public string Correo { get; set; } = null!;
    public string Telefono { get; set; } = null!;
    public bool Activo { get; set; }

    public List<EstudiantePropuestaResponseDto> Propuestas { get; set; } = [];
}
