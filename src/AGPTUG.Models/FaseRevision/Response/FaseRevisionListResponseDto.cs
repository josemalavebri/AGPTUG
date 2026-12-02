namespace AGPTUG.Models.FaseRevision.Response;

public class FaseRevisionListResponseDto
{
    public int Id { get; set; }

    public int RevisionId { get; set; }

    public int FaseId { get; set; }
    public string NombreFase { get; set; } = null!;

    public DateTime FechaInicio { get; set; }
}
