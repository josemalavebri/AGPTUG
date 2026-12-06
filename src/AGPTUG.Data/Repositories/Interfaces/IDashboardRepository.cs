namespace AGPTUG.Data.Repositories.Interfaces;

public interface IDashboardRepository
{
    Task<DashboardResponseDto> GetDashboardAsync();
}