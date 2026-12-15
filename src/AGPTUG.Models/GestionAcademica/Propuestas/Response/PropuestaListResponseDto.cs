namespace AGPTUG.Models.GestionAcademica.Propuestas.Response;

public class PropuestaListResponseDto
{
    public int Id { get; set; }

    public DateTime FechaRegistro { get; set; }

    public int CicloAcademicoId { get; set; }

    public string CicloAcademico { get; set; } = string.Empty;

    public bool EsPiloto { get; set; }

    public bool Vigente { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public int NumeroVersionActual { get; set; }

    public List<PropuestaParticipanteResponseDto> Participantes { get; set; } = [];

}   