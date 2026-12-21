namespace AGPTUG.Models.GestionAcademica.PerfilUsuario.Request;

public class PerfilUsuarioPasswordUpdateRequestDto
{
    public string ContrasenaActual { get; set; } = string.Empty;

    public string NuevaContrasena { get; set; } = string.Empty;

    public string ConfirmarContrasena { get; set; } = string.Empty;
}
