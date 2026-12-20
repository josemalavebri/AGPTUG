namespace AGPTUG.Models.GestionAcademica.PerfilDocente.Response;

public class PerfilDocenteResponseDto
{
    public int Id { get; set; }

    public string NombreCompleto { get; set; } = string.Empty;

    public bool Activo { get; set; }
}
