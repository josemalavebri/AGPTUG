namespace AGPTUG.Models.GestionAcademica.Propuestas.Response;

public class PropuestaEditResponseDto
{
    public int Id { get; set; }

    public List<int> EstudiantesIds { get; set; } = new();

    public bool EsPiloto { get; set; }

    public int? PropuestaPilotoAntecedenteId { get; set; }

    public int SublineaInvestigacionId { get; set; }

    public bool TieneDocenteAuspiciante { get; set; }

    public int? DocenteAuspiciaId { get; set; }

    public bool EsProyectoFci { get; set; }

    public string? NombreFci { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string ObjetivoGeneral { get; set; } = string.Empty;

    public string ObjetivosEspecificos { get; set; } = string.Empty;

    public string Alcance { get; set; } = string.Empty;

    public string? Documento { get; set; }
}
