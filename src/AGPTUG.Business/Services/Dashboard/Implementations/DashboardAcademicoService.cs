namespace AGPTUG.Business.Services.Dashboard.Implementations;

public class DashboardAcademicoService : IDashboardAcademicoService
{
    private readonly IAutorizadorOperaciones _autorizador;
    private readonly IDashboardAcademicoRepository _repository;

    public DashboardAcademicoService(IDashboardAcademicoRepository repository,
        IAutorizadorOperaciones autorizador)
    {
        _autorizador = autorizador;
        _repository = repository;
    }

    public async Task<DashboardAcademicoResponseDto> GetDashboardAcademicoAsync(UsuarioActor actor)
    {
        _autorizador.Require(actor, Modulo.Dashboard, Accion.Consultar);
        return await _repository.GetDashboardAcademicoAsync();
    }

    
}