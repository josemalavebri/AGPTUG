namespace AGPTUG.Models.GestionAcademica.Propuestas.Response;

public class PropuestaResponseDto
{
    public int Id { get; set; }

    public DateTime FechaRegistro { get; set; }

    public bool Activa { get; set; }

    public int CicloAcademicoId { get; set; }

    public int? PropuestaPilotoAntecedenteId { get; set; }

    public int NumeroVersionActual { get; set; }

    public List<PropuestaParticipanteResponseDto> Participantes { get; set; } = [];
}