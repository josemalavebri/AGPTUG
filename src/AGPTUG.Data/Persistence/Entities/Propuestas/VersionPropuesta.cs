
namespace AGPTUG.Data.Persistence.Entities.Propuestas;

public class VersionPropuesta
{
    public int Id { get; set; }

    public int PropuestaId { get; set; }

    public int NumeroVersion { get; set; }

    public int? VersionAnteriorId { get; set; }

    public int SublineaInvestigacionId { get; set; }

    public string DocenteAuspicia { get; set; } = string.Empty;
    public bool TieneDocenteAuspiciante { get; set; } = false;

    public bool EsProyectoFci { get; set; } = false;
    public string? NombreFci { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string ObjetivoGeneral { get; set; } = string.Empty;

    public string ObjetivosEspecificos { get; set; } = string.Empty;

    public string Alcance { get; set; } = string.Empty;

    public string? Documento { get; set; }

    public DateTime FechaCreacion { get; set; }

    public bool EsActual { get; set; } = false;

    public Propuesta Propuesta { get; set; } = null!;

    public VersionPropuesta? VersionAnterior { get; set; }

    public ICollection<VersionPropuesta> VersionesPosteriores { get; set; }
        = new List<VersionPropuesta>();

    public SublineaInvestigacion SublineaInvestigacion { get; set; }
        = null!;

    public Piloto? Piloto { get; set; }

    public ICollection<Revisiones.Revision> Revisiones { get; set; }
        = new List<Revisiones.Revision>();
}
