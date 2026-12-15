namespace AGPTUG.Models.RevisionAcademica.Revisiones.Response;

public class EstadoRevisionResponseDto
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public bool EsFinal { get; set; }
}
