

namespace AGPTUG.Data.Repositories.Revisores.Interfaces;

public interface IRevisorRepository
{
    Task<List<RevisorListResponseDto>> GetAllAsync();

    Task<RevisorDetailResponseDto?> GetByIdAsync(int id);
}
