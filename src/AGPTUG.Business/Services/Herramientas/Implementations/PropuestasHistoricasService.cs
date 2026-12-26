namespace AGPTUG.Business.Services.Herramientas.Implementations;

public class PropuestasHistoricasService : IPropuestasHistoricasService
{
    private readonly IAutorizadorOperaciones _autorizador;
    private readonly IPropuestasHistoricasRepository _propuestasHistoricasRepository;

    public PropuestasHistoricasService(
        IPropuestasHistoricasRepository propuestasHistoricasRepository,
        IAutorizadorOperaciones autorizador)
    {
        _autorizador = autorizador;
        _propuestasHistoricasRepository = propuestasHistoricasRepository;
    }

    public async Task<PagedResult<PropuestaHistoricaDto>> GetAllAsync(
        UsuarioActor actor,
        int page,
        int pageSize,
        string? search)
    {
        _autorizador.Require(actor, Modulo.Herramientas, Accion.Consultar);
        return await _propuestasHistoricasRepository.GetAllAsync(
            page,
            pageSize,
            search);
    }

    public async Task<PropuestaHistoricaDto?> GetByIdAsync(
        UsuarioActor actor,
        int id)
    {
        _autorizador.Require(actor, Modulo.Herramientas, Accion.Consultar);
        return await _propuestasHistoricasRepository.GetByIdAsync(id);
    }
}