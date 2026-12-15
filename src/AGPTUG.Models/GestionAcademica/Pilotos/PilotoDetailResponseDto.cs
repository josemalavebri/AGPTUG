namespace AGPTUG.Models.GestionAcademica.Pilotos;

public class PilotoDetailResponseDto
{
    public int Id { get; set; }

    public int VersionPropuestaId { get; set; }

    public int CicloInicioId { get; set; }

    public string CicloInicio { get; set; } = string.Empty;

    public DateTime FechaCreacion { get; set; }

    public bool Activo { get; set; }

    public string EstadoVigencia { get; set; } = string.Empty;

    public List<PilotoCicloVigenciaResponseDto> CiclosVigencia { get; set; } = [];

    public PilotoPropuestaResponseDto PropuestaOriginal { get; set; } = null!;

    public List<PilotoPropuestaResponseDto> PropuestasDerivadas { get; set; } = [];
}