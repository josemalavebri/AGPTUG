namespace AGPTUG.Models.GestionUsuarios.PerfilUsuario.Response;

public class PerfilUsuarioDetailResponseDto
{
    public int Id { get; set; }

    public string Cedula { get; set; } = string.Empty;

    public string Nombres { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;
    public string CorreoPersonal { get; set; } = string.Empty;
    public string? CorreoInstitucional { get; set; }

    public string Telefono { get; set; } = string.Empty;

    public string? TituloTercerNivel { get; set; }

    public string? TituloCuartoNivel { get; set; }

    public string? TipoTrabajoTitulacion { get; set; }

    public string? Carrera { get; set; }

    public List<string> AreasConocimiento { get; set; } = [];
}
