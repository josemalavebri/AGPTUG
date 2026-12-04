namespace AGPTUG.Models.Pilotos.Response;

public class PropuestaDerivadaResponseDto
{
    public int Id { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string CicloAcademico { get; set; } = string.Empty;

    public DateTime FechaRegistro { get; set; }

    public bool Activa { get; set; }
}
