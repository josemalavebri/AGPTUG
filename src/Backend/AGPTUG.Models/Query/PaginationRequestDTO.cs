namespace AGPTUG.Models.Query;

public class PaginationRequestDTO
{
    public int Draw { get; set; }
    public int Start { get; set; }
    public int Length { get; set; }
}