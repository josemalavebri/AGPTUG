namespace AGPTUG.Models.Usuario.Request;

public class UsuarioCreateRequestDto
{
    public string Nombre { get; set; } = null!;
    public string Correo { get; set; } = null!;
    public string Contrasena { get; set; } = null!;

    public List<int> IdsRoles { get; set; } = [];
}