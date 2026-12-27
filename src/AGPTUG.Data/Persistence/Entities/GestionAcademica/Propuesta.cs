namespace AGPTUG.Data.Persistence.Entities.GestionAcademica;

public class Propuesta
{
    public int Id { get; set; }

    public int CicloAcademicoId { get; set; }

    public bool EsPiloto { get; set; }

    public int? PropuestaPilotoAntecedenteId { get; set; }

    public DateTime FechaRegistro { get; set; }

    public bool Activo { get; set; } = true;

    public CicloAcademico CicloAcademico { get; set; } = null!;

    public Propuesta? PilotoAntecedente { get; set; }

    public ICollection<Propuesta> PropuestasDerivadas { get; set; }
        = new List<Propuesta>();

    public ICollection<Asignacion> Asignaciones { get; set; }
        = new List<Asignacion>();

    public ICollection<ParticipacionPropuesta> Participaciones { get; set; }
        = new List<ParticipacionPropuesta>();

    public ICollection<VersionPropuesta> Versiones { get; set; }
        = new List<VersionPropuesta>();
}
