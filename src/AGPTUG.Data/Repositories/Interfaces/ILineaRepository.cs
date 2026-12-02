
namespace AGPTUG.Data.Repositories.Interfaces;

public interface ILineaRepository
{
    Task<List<LineaListResponseDto>> GetAllAsync();
}
