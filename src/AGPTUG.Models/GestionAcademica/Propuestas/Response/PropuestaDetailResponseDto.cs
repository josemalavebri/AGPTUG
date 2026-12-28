namespace AGPTUG.Models.GestionAcademica.Propuestas.Response;

public class PropuestaDetailResponseDto
{
    public int Id { get; set; }

    public DateTime FechaRegistro { get; set; }

    public bool Activa { get; set; }

    public bool EsPiloto { get; set; }

    public int CicloAcademicoId { get; set; }

    public string CicloAcademico { get; set; } = string.Empty;

    public int? PropuestaPilotoAntecedenteId { get; set; }

    public List<PropuestaParticipanteResponseDto> Participantes { get; set; } = [];

    public VersionPropuestaResponseDto? VersionActual { get; set; }

    public List<VersionPropuestaResponseDto> Versiones { get; set; } = [];
}
