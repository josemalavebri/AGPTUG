using AGPTUG.Models.GestionUsuarios.PerfilUsuario.Response.Options;

namespace AGPTUG.Models.GestionUsuarios.PerfilUsuario.Response;

public class PerfilUsuarioEditResponseDto
{
    public bool TienePerfilDocente { get; set; }
    // Datos personales
    public string Cedula { get; set; } = string.Empty;

    public string Nombres { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;
    public string CorreoPersonal { get; set; } = string.Empty;
    public string? CorreoInstitucional { get; set; }

    public string Telefono { get; set; } = string.Empty;

    // Datos académicos
    public string TituloTercerNivel { get; set; } = string.Empty;

    public string? TituloCuartoNivel { get; set; }

    public int TipoTrabajoTitulacionId { get; set; }

    public string TipoTrabajoTitulacion { get; set; } = string.Empty;

    // Áreas seleccionadas
    public List<int> AreasConocimientoIds { get; set; } = [];

    public List<string> AreasConocimiento { get; set; } = [];

    // Opciones disponibles
    public List<TipoTrabajoTitulacionOptionDto> TiposTrabajosTitulacion { get; set; } = [];

    public List<AreaConocimientoOptionDto> AreasConocimientoDisponibles { get; set; } = [];
}
