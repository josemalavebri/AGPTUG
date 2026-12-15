namespace AGPTUG.Models.RevisionAcademica.Revisores;

public class RevisorListResponseDto
{
    public int Id { get; set; }

    public string Cedula { get; set; } = string.Empty;

    public string NombreCompleto { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;

    public int TotalAsignaciones { get; set; }

    public int RevisionesPendientes { get; set; }

    public int RevisionesEnProceso { get; set; }

    public int RevisionesPendientesEstudiante { get; set; }

    public int RevisionesFinalizadas { get; set; }
}
