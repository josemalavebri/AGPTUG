
namespace AGPTUG.Data.Repositories.Interfaces;

public interface IEstadoRevisionRepository
{
    Task<List<EstadoRevisionListResponseDto>> GetAllAsync();
}
