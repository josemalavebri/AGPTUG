namespace AGPTUG.Models.Usuario.Response;

public class UsuarioByIdResponseDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string Correo { get; set; } = null!;

    public List<UsuarioRolResponseDto> Roles { get; set; } = [];
}