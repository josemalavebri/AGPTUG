namespace AGPTUG.Data.Repositories.Revisores.Interfaces;

public interface IRevisoresRepository
{
    Task<List<RevisorListResponseDto>> GetAllAsync();

    Task<RevisorDetailResponseDto?> GetByIdAsync(int id);
}
