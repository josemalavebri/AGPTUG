namespace AGPTUG.Business.Services.GestionAcademica.Interfaces;

public interface IPilotosService
{
    Task<List<PilotoListResponseDto>> GetAllAsync(PilotoQueryDto query);

    Task<PilotoDetailResponseDto?> GetDetailAsync(int id);

    Task<bool> ExistsAsync(int id);

}
