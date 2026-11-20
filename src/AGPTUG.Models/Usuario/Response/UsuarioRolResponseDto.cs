namespace AGPTUG.Models.Usuario.Response;

public class UsuarioRolResponseDto
{
    public int RolId { get; set; }
    public string Nombre { get; set; } = null!;
    public bool Activo { get; set; }
    public DateTime FechaAsignacion { get; set; }
}
