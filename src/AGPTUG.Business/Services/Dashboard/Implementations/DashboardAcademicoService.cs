namespace AGPTUG.Business.Services.Dashboard.Implementations;

public class DashboardAcademicoService : IDashboardAcademicoService
{
    private readonly IDashboardAcademicoRepository _repository;

    public DashboardAcademicoService(IDashboardAcademicoRepository repository)
    {
        _repository = repository;
    }

    public async Task<DashboardAcademicoResponseDto> GetDashboardAcademicoAsync()
    {
        return await _repository.GetDashboardAcademicoAsync();
    }

    
}