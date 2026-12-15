namespace AGPTUG.Models.GestionAcademica.Pilotos;

public class PropuestaRelacionadaResponseDto
{
    public int Id { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public int NumeroVersion { get; set; }

    public string CicloAcademico { get; set; } = string.Empty;

    public DateTime FechaRegistro { get; set; }

    public bool Activo { get; set; }
}