

namespace AGPTUG.Data.Repositories.Interfaces;

public interface IDashboardAcademicoRepository
{
    Task<DashboardAcademicoResponseDto> GetDashboardAcademicoAsync();
}