namespace AGPTUG.Models.Propuesta.Response;

public class PropuestaEstudianteResponseDto
{
    public int Id { get; set; }
    public string Cedula { get; set; } = null!;
    public string Nombres { get; set; } = null!;
    public string Apellidos { get; set; } = null!;
}
