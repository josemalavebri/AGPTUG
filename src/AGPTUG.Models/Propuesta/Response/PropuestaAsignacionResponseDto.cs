namespace AGPTUG.Models.Propuesta.Response;

public class PropuestaAsignacionResponseDto
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public string Revisor { get; set; } = null!;

    public int EstadoRevisionId { get; set; }
    public string EstadoRevision { get; set; } = null!;
}
