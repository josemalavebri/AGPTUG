
namespace AGPTUG.Models.GestionAcademica.Estudiantes.Request;

public class EstudianteCreateRequestDto
{
    public string Cedula { get; set; } = string.Empty;

    public string Nombres { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    public string CorreoPersonal { get; set; } = string.Empty;
    public string CorreoInstitucional { get; set; } = string.Empty;

    public int CarreraId { get; set; }

    public string Telefono { get; set; } = string.Empty;
}
