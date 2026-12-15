namespace AGPTUG.Business.Services.RevisionAcademica.Seguimientos.Implementations;

public class SeguimientosService : ISeguimientosService
{
    private readonly ISeguimientosRepository _repository;

    public SeguimientosService(ISeguimientosRepository repository)
    {
        _repository = repository;
    }

    public async Task<SeguimientoResponseDto> GetSeguimientoAsync()
    {
        return await _repository.GetSeguimientoGestionAsync();
    }
}
