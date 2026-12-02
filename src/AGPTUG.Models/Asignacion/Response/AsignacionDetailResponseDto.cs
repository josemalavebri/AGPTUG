namespace AGPTUG.Models.Asignacion.Response;

public class AsignacionDetailResponseDto
{
    public int Id { get; set; }

    public AsignacionPropuestaResponseDto Propuesta { get; set; } = null!;
    public AsignacionUsuarioResponseDto Usuario { get; set; } = null!;

    public AsignacionRevisionResponseDto Revision { get; set; } = null!;
}
