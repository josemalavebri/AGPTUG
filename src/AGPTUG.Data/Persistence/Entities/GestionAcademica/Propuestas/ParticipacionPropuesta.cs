namespace AGPTUG.Data.Persistence.Entities.GestionAcademica.Propuestas;

public class ParticipacionPropuesta
{
    public int Id { get; set; }

    public int PropuestaId { get; set; }

    public int EstudianteId { get; set; }

    public int CicloAcademicoId { get; set; }

    public Propuesta Propuesta { get; set; } = null!;

    public Estudiantes.Estudiante Estudiante { get; set; } = null!;

    public CicloAcademico CicloAcademico { get; set; } = null!;
}
