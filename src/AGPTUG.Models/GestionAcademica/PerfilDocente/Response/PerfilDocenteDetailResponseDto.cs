namespace AGPTUG.Models.GestionAcademica.PerfilDocente.Response;

public class PerfilDocenteDetailResponseDto
{
    public int Id { get; set; }

    public int PersonaId { get; set; }

    public string Cedula { get; set; } = string.Empty;

    public string Nombres { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;

    public string TituloAcademico { get; set; } = string.Empty;

    public string Especialidad { get; set; } = string.Empty;

    public int TipoTrabajoTitulacionId { get; set; }

    public string TipoTrabajoTitulacion { get; set; } = string.Empty;

    public List<int> AreasConocimientoIds { get; set; } = [];

    public List<string> AreasConocimiento { get; set; } = [];
}
