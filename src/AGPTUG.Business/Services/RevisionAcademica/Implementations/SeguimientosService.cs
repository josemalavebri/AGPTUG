namespace AGPTUG.Business.Services.RevisionAcademica.Implementations;

public class SeguimientosService : ISeguimientosService
{
    private readonly IAutorizadorOperaciones _autorizador;
    private readonly ISeguimientosRepository _repository;

    public SeguimientosService(ISeguimientosRepository repository,
        IAutorizadorOperaciones autorizador)
    {
        _autorizador = autorizador;
        _repository = repository;
    }

    public async Task<SeguimientoResponseDto> GetSeguimientoAsync(UsuarioActor actor)
    {
        _autorizador.Require(actor, Modulo.Seguimiento, Accion.Consultar);
        return await _repository.GetSeguimientoGestionAsync();
    }
}
