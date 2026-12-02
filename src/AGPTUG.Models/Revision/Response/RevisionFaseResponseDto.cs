namespace AGPTUG.Models.Revision.Response;

public class RevisionFaseResponseDto
{
    public int Id { get; set; }
    public int FaseId { get; set; }
    public string Nombre { get; set; } = null!;
    public DateTime FechaInicio { get; set; }
}
