namespace AGPTUG.Business.Services.Revisiones.Interfaces;

public interface IRevisoresService
{
    Task<List<RevisorListResponseDto>> GetAllAsync();
    Task<RevisorDetailResponseDto?> GetByIdAsync(int id);
}
