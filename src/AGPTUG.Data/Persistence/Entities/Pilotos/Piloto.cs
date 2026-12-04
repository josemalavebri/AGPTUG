namespace AGPTUG.Data.Persistence.Entities.Pilotos;

public class Piloto
{
    public int Id { get; set; }

    public int VersionAprobadaId { get; set; }

    public int CicloInicioId { get; set; }

    public bool Activo { get; set; } = true;

    public DateTime FechaCreacion { get; set; }

    public Propuestas.VersionPropuesta VersionAprobada { get; set; } = null!;

    public Academico.CicloAcademico CicloInicio { get; set; } = null!;

    public ICollection<Propuestas.Propuesta> PropuestasDerivadas { get; set; }
        = new List<Propuestas.Propuesta>();
}
