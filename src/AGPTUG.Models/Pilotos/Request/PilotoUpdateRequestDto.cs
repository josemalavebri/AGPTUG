namespace AGPTUG.Models.Pilotos.Request;

public class PilotoUpdateRequestDto
{
    public string Titulo { get; set; } = string.Empty;

    public int CicloInicioId { get; set; }

    public bool Activo { get; set; }
}