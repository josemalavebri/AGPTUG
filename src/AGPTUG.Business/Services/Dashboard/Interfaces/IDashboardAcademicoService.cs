namespace AGPTUG.Business.Services.Dashboard.Interfaces;

public interface IDashboardAcademicoService
{
    Task<DashboardAcademicoResponseDto> GetDashboardAcademicoAsync(UsuarioActor actor);
}