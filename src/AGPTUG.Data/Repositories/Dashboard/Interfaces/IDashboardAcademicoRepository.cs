

namespace AGPTUG.Data.Repositories.Dashboard.Interfaces;

public interface IDashboardAcademicoRepository
{
    Task<DashboardAcademicoResponseDto> GetDashboardAcademicoAsync();
}