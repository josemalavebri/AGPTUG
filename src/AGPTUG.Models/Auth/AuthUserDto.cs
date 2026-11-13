namespace AGPTUG.Models.Auth;

public class AuthUserDto
{
    public int IdUsuario { get; set; }

    public string Nombre { get; set; } = null!;

    public string Apellido { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public int IdRol { get; set; }

    public string Rol { get; set; } = null!;

    public int? IdDepartamento { get; set; }
}

