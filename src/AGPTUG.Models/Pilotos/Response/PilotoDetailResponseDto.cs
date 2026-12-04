namespace AGPTUG.Models.Pilotos.Response;

public class PilotoDetailResponseDto
{
    public int Id { get; set; }

    public int VersionAprobadaId { get; set; }

    public int NumeroVersion { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public int CicloInicioId { get; set; }

    public string CicloInicio { get; set; } = string.Empty;

    public bool Activo { get; set; }

    public List<PropuestaDerivadaResponseDto> PropuestasDerivadas { get; set; } = [];
}
