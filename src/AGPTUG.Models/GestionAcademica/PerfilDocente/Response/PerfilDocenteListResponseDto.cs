namespace AGPTUG.Models.GestionAcademica.PerfilDocente.Response;

public class PerfilDocenteListResponseDto
{
    public int Id { get; set; }

    public int PersonaId { get; set; }

    public string Cedula { get; set; } = string.Empty;

    public string Nombres { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    public string TituloTercerNivel { get; set; } = string.Empty;

    public string? TituloCuartoNivel { get; set; }

    public string TipoTrabajoTitulacion { get; set; } = string.Empty;
}
