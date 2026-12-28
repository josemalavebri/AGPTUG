namespace AGPTUG.Models.RevisionAcademica.Revisiones.Response;

public class RevisionPropuestaDetailResponseDto
{
    public int Id { get; set; }

    public DateTime FechaRegistro { get; set; }

    public bool Activa { get; set; }

    public int CicloAcademicoId { get; set; }

    public string CicloAcademico { get; set; } = string.Empty;

    public int? PropuestaPilotoAntecedenteId { get; set; }

    public List<RevisionParticipanteResponseDto> Participantes { get; set; } = [];
}