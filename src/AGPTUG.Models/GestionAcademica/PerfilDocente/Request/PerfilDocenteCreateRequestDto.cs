namespace AGPTUG.Models.GestionAcademica.PerfilDocente.Request;

public class PerfilDocenteCreateRequestDto
{
    public int PersonaId { get; set; }

    public string TituloAcademico { get; set; } = string.Empty;

    public string Especialidad { get; set; } = string.Empty;

    public int TipoTrabajoTitulacionId { get; set; }

    public List<int> AreasConocimientoIds { get; set; } = [];
}
