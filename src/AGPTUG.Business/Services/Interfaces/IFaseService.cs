namespace AGPTUG.Business.Services.Interfaces;

public interface IFaseService
{
    Task<List<FaseListResponseDto>> GetAllAsync();
}
