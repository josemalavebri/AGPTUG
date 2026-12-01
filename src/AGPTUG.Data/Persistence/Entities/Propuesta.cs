namespace AGPTUG.Data.Persistence.Entities;

public class Propuesta
{
    public int Id { get; set; }

    public int Estudiante1Id { get; set; }
    public int? Estudiante2Id { get; set; }

    public string Titulo { get; set; } = null!;
    public string ObjetivoGeneral { get; set; } = null!;
    public string ObjetivosEspecificos { get; set; } = null!;
    public string Alcance { get; set; } = null!;
    public string Documento { get; set; } = null!;

    public Estudiante Estudiante1 { get; set; } = null!;
    public Estudiante? Estudiante2 { get; set; }

    public Asignacion Asignacion { get; set; } = null!;
}
