namespace AGPTUG.Models.Usuario.Request;

public class UsuarioCreateRequestDto
{
    public string Nombres { get; set; } = null!;
    public string Apellidos { get; set; } = null!;
    public string Cedula { get; set; } = null!;
    public string Correo { get; set; } = null!;
    public string Telefono { get; set; } = null!;
    public string Contrasena { get; set; } = null!;
    public int TipoTrabajoTitulacionId { get; set; }
    public List<int> IdsRoles { get; set; } = [];
}
