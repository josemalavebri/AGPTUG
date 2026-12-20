namespace AGPTUG.Data.Persistence.Entities.GestionAcademica.Propuestas;

public class Propuesta
{
    public int Id { get; set; }

    public int CicloAcademicoId { get; set; }

    public int? PilotoAntecedenteId { get; set; }

    public DateTime FechaRegistro { get; set; }

    public bool Activo { get; set; } = true;

    public CicloAcademico CicloAcademico { get; set; } = null!;

    public Piloto? Piloto { get; set; }

    public ICollection<Asignacion> Asignaciones { get; set; }
        = new List<Asignacion>();

    public ICollection<ParticipacionPropuesta> Participaciones { get; set; }
        = new List<ParticipacionPropuesta>();

    public ICollection<VersionPropuesta> Versiones { get; set; }
        = new List<VersionPropuesta>();
}