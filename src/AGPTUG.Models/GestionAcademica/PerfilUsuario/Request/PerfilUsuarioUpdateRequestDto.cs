namespace AGPTUG.Models.GestionAcademica.PerfilUsuario.Request;

public class PerfilUsuarioUpdateRequestDto
{
    public string Cedula { get; set; } = string.Empty;

    public string Nombres { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;

    public string Telefono { get; set; } = string.Empty;

    public string TituloTercerNivel { get; set; } = string.Empty;

    public string TituloCuartoNivel { get; set; } = string.Empty;

    public int TipoTrabajoTitulacionId { get; set; }

    public List<int> AreasConocimientoIds { get; set; } = [];
}
