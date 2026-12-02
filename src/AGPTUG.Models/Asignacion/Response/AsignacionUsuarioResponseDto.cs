namespace AGPTUG.Models.Asignacion.Response;

public class AsignacionUsuarioResponseDto
{
    public int Id { get; set; }
    public string Nombres { get; set; } = null!;
    public string Apellidos { get; set; } = null!;
    public string Correo { get; set; } = null!;
}
