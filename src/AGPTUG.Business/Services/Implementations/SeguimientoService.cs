namespace AGPTUG.Business.Services.Implementations;

public class SeguimientoService : ISeguimientoService
{
    private readonly ISeguimientoRepository _repository;

    public SeguimientoService(ISeguimientoRepository repository)
    {
        _repository = repository;
    }

    public async Task<SeguimientoResponseDto> GetSeguimientoAsync()
    {
        return await _repository.GetSeguimientoGestionAsync();
    }


}