namespace AGPTUG.Models.Usuario.Response;

public class UsuarioResponseDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string Correo { get; set; } = null!;
}