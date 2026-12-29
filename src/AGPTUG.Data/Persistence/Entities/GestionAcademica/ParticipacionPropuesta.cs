namespace AGPTUG.Data.Persistence.Entities.GestionAcademica;

public class ParticipacionPropuesta
{
    public int Id { get; set; }

    public int PropuestaId { get; set; }

    public int EstudianteId { get; set; }

    public int CicloAcademicoId { get; set; }

    public bool Activo { get; set; } = true;

    public Propuesta Propuesta { get; set; } = null!;

    public Estudiante Estudiante { get; set; } = null!;

    public CicloAcademico CicloAcademico { get; set; } = null!;
}
