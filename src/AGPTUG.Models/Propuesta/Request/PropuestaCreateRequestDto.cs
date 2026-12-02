namespace AGPTUG.Models.Propuesta.Request;

public class PropuestaCreateRequestDto
{
    public int Estudiante1Id { get; set; }
    public int? Estudiante2Id { get; set; }

    public string Titulo { get; set; } = null!;
    public string ObjetivoGeneral { get; set; } = null!;
    public string ObjetivosEspecificos { get; set; } = null!;
    public string Alcance { get; set; } = null!;
    public string Documento { get; set; } = null!;
    public bool Piloto { get; set; }
}
