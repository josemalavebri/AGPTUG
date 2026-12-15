namespace AGPTUG.Models.GestionAcademica.Propuestas.Response;

public class PropuestaParticipanteResponseDto
{
    public int EstudianteId { get; set; }

    public string Cedula { get; set; } = string.Empty;

    public string Nombres { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;
}
