namespace AGPTUG.Data.Persistence.Entities.Propuestas;

public class Propuesta
{
    public int Id { get; set; }

    public int CicloAcademicoId { get; set; }

    public int? PilotoId { get; set; }

    public DateTime FechaRegistro { get; set; }

    public bool Activo { get; set; } = true;

    public Academico.CicloAcademico CicloAcademico { get; set; } = null!;

    public Pilotos.Piloto? Piloto { get; set; }

    public ICollection<Revisiones.Asignacion> Asignaciones { get; set; }
        = new List<Revisiones.Asignacion>();

    public ICollection<ParticipacionPropuesta> Participaciones { get; set; }
        = new List<ParticipacionPropuesta>();

    public ICollection<VersionPropuesta> Versiones { get; set; }
        = new List<VersionPropuesta>();
}