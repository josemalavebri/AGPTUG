namespace AGPTUG.Business.Services.Revisiones.Interfaces;

public interface IRevisorService
{
    Task<List<RevisorListResponseDto>> GetAllAsync();

    Task<RevisorDetailResponseDto?> GetByIdAsync(int id);
}
