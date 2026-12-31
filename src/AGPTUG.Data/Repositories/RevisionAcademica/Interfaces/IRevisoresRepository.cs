namespace AGPTUG.Data.Repositories.RevisionAcademica.Interfaces;

public interface IRevisoresRepository
{
    Task<List<RevisorListResponseDto>> GetAllAsync(OrderQueryDto? query = null);

    Task<RevisorDetailResponseDto?> GetByIdAsync(int id);
}
