using System.ComponentModel.DataAnnotations;
namespace AGPTUG.Models.RevisionAcademica.Asignaciones.Request;

public class AsignacionCreateRequestDto
{
    [Range(1, int.MaxValue)]
    public int PropuestaId { get; set; }

    [Range(1, int.MaxValue)]
    public int UsuarioId { get; set; }
}

