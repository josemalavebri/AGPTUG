namespace AGPTUG.Models.GestionAcademica.Pilotos;

public class PilotoQueryDto
{
    public EOrderDirection Orden { get; set; } = EOrderDirection.Desc;
    public string? Buscar { get; set; }
}
