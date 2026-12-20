namespace AGPTUG.Business.Services.RevisionAcademica.Interfaces;

public interface IRevisoresService
{
    Task<List<RevisorListResponseDto>> GetAllAsync();
    Task<RevisorDetailResponseDto?> GetByIdAsync(int id);
}
