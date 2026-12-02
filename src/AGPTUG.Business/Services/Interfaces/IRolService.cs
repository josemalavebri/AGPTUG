namespace AGPTUG.Business.Services.Interfaces;

public interface IRolService
{
    Task<List<RolListResponseDto>> GetAllAsync();
}
