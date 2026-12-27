namespace AGPTUG.Data.Persistence.Entities.GestionAcademica;

public class Estudiante
{
    public int Id { get; set; }
    public int PersonaId { get; set; }
    public bool Activo { get; set; } = true;

    public Persona Persona { get; set; } = null!;
    public ICollection<ParticipacionPropuesta> Participaciones { get; set; }
        = new List<ParticipacionPropuesta>();
}
    