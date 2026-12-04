
namespace AGPTUG.Data.Persistence.Entities.Academico;

public class CicloAcademico
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaFin { get; set; }

    public int Orden { get; set; }

    public int EstadoCicloId { get; set; }

    public EstadoCiclo EstadoCiclo { get; set; } = null!;

    public ICollection<Propuestas.Propuesta> Propuestas { get; set; }
        = new List<Propuestas.Propuesta>();

    public ICollection<Propuestas.ParticipacionPropuesta> Participaciones { get; set; }
        = new List<Propuestas.ParticipacionPropuesta>();

    public ICollection<Pilotos.Piloto> Pilotos { get; set; }
        = new List<Pilotos.Piloto>();
}
