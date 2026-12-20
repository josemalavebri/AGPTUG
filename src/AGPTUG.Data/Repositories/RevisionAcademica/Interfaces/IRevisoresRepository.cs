namespace AGPTUG.Data.Repositories.RevisionAcademica.Interfaces;

public interface IRevisoresRepository
{
    Task<List<RevisorListResponseDto>> GetAllAsync();

    Task<RevisorDetailResponseDto?> GetByIdAsync(int id);
}
