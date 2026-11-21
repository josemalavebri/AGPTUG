namespace AGPTUG.Data.Repositories.Interfaces;

public interface IRolRepository
{
    Task<List<RolResponseDto>> GetAllAsync();
}