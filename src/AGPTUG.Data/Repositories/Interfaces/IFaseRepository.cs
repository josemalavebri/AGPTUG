namespace AGPTUG.Data.Repositories.Interfaces;

public interface IFaseRepository
{
    Task<List<FaseListResponseDto>> GetAllAsync();
}
