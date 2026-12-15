namespace AGPTUG.Models.GestionAcademica.Pilotos;

public class PilotoVersionResponseDto
{
    public int Id { get; set; }

    public int NumeroVersion { get; set; }

    public int? VersionAnteriorId { get; set; }

    public int SublineaInvestigacionId { get; set; }

    public string DocenteAuspicia { get; set; } = string.Empty;

    public bool TieneDocenteAuspiciante { get; set; }

    public bool EsProyectoFci { get; set; }

    public string? NombreFci { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string ObjetivoGeneral { get; set; } = string.Empty;

    public string ObjetivosEspecificos { get; set; } = string.Empty;

    public string Alcance { get; set; } = string.Empty;

    public string? Documento { get; set; }

    public DateTime FechaCreacion { get; set; }

    public bool EsActual { get; set; }

    public List<PilotoRevisionResponseDto> Revisiones { get; set; } = [];
}