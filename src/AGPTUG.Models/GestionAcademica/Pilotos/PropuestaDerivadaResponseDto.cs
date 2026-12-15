namespace AGPTUG.Models.GestionAcademica.Pilotos;

public class PilotoPropuestaResponseDto
{
    public int Id { get; set; }

    public int CicloAcademicoId { get; set; }

    public string CicloAcademico { get; set; } = string.Empty;

    public DateTime FechaRegistro { get; set; }

    public bool Activo { get; set; }

    public List<PilotoVersionResponseDto> Versiones { get; set; } = [];
}