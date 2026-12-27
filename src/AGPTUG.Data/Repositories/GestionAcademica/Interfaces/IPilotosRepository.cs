namespace AGPTUG.Data.Repositories.GestionAcademica.Interfaces;

public interface IPilotosRepository
{
    Task<List<PilotoListResponseDto>> GetAllAsync(PilotoQueryDto query);

    Task<PilotoDetailResponseDto?> GetDetailAsync(int id);

    Task<bool> ExistsAsync(int id);

    Task<bool> ExistsDisponibleAsync(int id, int cicloVigenteId);

}
