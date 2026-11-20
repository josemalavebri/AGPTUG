namespace AGPTUG.Models.Usuario.Response;

public class UsuarioResponseDto
{
    public int Id { get; set; }
    public string Nombres { get; set; } = null!;
    public string Apellidos { get; set; } = null!;
    public string Correo { get; set; } = null!;
    public bool Activo { get; set; }
}
