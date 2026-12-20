namespace AGPTUG.Models.GestionAcademica.PerfilDocente.Response;

public class PersonaDisponibleResponseDto
{
    public int Id { get; set; }

    public string Cedula { get; set; } = string.Empty;

    public string Nombres { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;

    public bool TienePerfilInactivo { get; set; }
}
