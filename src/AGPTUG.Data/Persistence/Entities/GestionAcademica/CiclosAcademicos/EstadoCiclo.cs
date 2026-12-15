namespace AGPTUG.Data.Persistence.Entities.Academico;

public class EstadoCiclo
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public ICollection<CicloAcademico> CiclosAcademicos { get; set; }
        = new List<CicloAcademico>();
}
