namespace AGPTUG.Models.GestionAcademica.Estudiantes.Response;

public class EstudianteDetailResponseDto
{
    public int Id { get; set; }

    public string Cedula { get; set; } = string.Empty;

    public string Nombres { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;
    public string CorreoPersonal { get; set; } = string.Empty;
    public string CorreoInstitucional { get; set; } = string.Empty;

    public string Telefono { get; set; } = string.Empty;

    public int CarreraId { get; set; }

    public string Carrera { get; set; } = string.Empty;

    public bool Activo { get; set; }
}
