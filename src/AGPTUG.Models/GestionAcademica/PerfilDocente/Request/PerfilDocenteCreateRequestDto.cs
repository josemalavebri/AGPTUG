namespace AGPTUG.Models.GestionAcademica.PerfilDocente.Request;

public class PerfilDocenteCreateRequestDto
{
    public int PersonaId { get; set; }

    public string TituloTercerNivel { get; set; } = string.Empty;

    public string? TituloCuartoNivel { get; set; }

    public int TipoTrabajoTitulacionId { get; set; }

    public List<int> AreasConocimientoIds { get; set; } = [];
}
