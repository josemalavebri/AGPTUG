namespace AGPTUG.Business.Services.Interfaces;

public interface IRevisorService
{
    Task<List<RevisorListResponseDto>> GetAllAsync();

    Task<RevisorDetailResponseDto?> GetByIdAsync(int id);
}
