public class PilotoDetailResponseDto
{
    public int Id { get; set; }

    public int VersionPropuestaId { get; set; }
    public int NumeroVersion { get; set; }
    public string Titulo { get; set; } = string.Empty;

    public int CicloInicioId { get; set; }
    public string CicloInicio { get; set; } = string.Empty;

    public DateTime FechaCreacion { get; set; }

    // Estado administrativo
    public bool Activo { get; set; }

    // Vigencia calculada
    public string EstadoVigencia { get; set; } = string.Empty;

    // Ciclos comprendidos en la vigencia
    public List<PilotoCicloVigenciaResponseDto> CiclosVigencia { get; set; } = [];

    // Propuestas desarrolladas a partir del piloto
    public List<PropuestaRelacionadaResponseDto> PropuestasRelacionadas { get; set; } = [];
}