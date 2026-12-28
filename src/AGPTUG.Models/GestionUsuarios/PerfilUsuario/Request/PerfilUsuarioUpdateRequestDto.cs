namespace AGPTUG.Models.GestionUsuarios.PerfilUsuario.Request;

public class PerfilUsuarioUpdateRequestDto
{
    public bool TienePerfilDocente { get; set; }
    public string Cedula { get; set; } = string.Empty;

    public string Nombres { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    public string CorreoPersonal { get; set; } = string.Empty;
    public string? CorreoInstitucional { get; set; }

    public string Telefono { get; set; } = string.Empty;

    public string TituloTercerNivel { get; set; } = string.Empty;

    public string? TituloCuartoNivel { get; set; }

    public int TipoTrabajoTitulacionId { get; set; }

    public List<int> AreasConocimientoIds { get; set; } = [];
}
