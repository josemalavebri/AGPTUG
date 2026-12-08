namespace AGPTUG.Business.Services.Interfaces;

public interface IDashboardAcademicoService
{
    Task<DashboardAcademicoResponseDto> GetDashboardAcademicoAsync();
}