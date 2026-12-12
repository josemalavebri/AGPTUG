

namespace AGPTUG.Data.Repositories.Interfaces;

public interface IRevisorRepository
{
    Task<List<RevisorListResponseDto>> GetAllAsync();

    Task<RevisorDetailResponseDto?> GetByIdAsync(int id);
}
