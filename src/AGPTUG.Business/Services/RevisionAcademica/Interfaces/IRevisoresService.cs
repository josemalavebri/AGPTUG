namespace AGPTUG.Business.Services.RevisionAcademica.Interfaces;

public interface IRevisoresService
{
    Task<List<RevisorListResponseDto>> GetAllAsync(OrderQueryDto? query = null);
    Task<RevisorDetailResponseDto?> GetByIdAsync(int id);
}
