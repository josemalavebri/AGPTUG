namespace AGPTUG.Data.Persistence.Entities.GestionAcademica.CiclosAcademicos;

public class CicloAcademico
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaFin { get; set; }

    public int EstadoCicloId { get; set; }

    public EstadoCiclo EstadoCiclo { get; set; } = null!;

    public ICollection<Propuesta> Propuestas { get; set; }
        = new List<Propuesta>();

    public ICollection<ParticipacionPropuesta> Participaciones { get; set; }
        = new List<ParticipacionPropuesta>();

    public ICollection<Piloto> Pilotos { get; set; }
        = new List<Piloto>();
}
