namespace AGPTUG.Business.Services.Interfaces;

public interface ILineaService
{
    Task<List<LineaListResponseDto>> GetAllAsync();
}
