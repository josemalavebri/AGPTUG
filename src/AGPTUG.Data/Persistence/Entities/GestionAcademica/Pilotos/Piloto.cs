namespace AGPTUG.Data.Persistence.Entities.GestionAcademica.Pilotos;

public class Piloto
{
    public int Id { get; set; }
    public int VersionPropuestaId { get; set; }
    public int CicloInicioId { get; set; }
    public bool Activo { get; set; } = true;
    public DateTime FechaCreacion { get; set; }
    public VersionPropuesta VersionPropuesta { get; set; } = null!;
    public CicloAcademico CicloInicio { get; set; } = null!;
    public ICollection<Propuesta> PropuestasDerivadas { get; set; }
        = new List<Propuesta>();
}
