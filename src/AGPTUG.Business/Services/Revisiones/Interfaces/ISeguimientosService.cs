namespace AGPTUG.Business.Services.Revisiones.Interfaces;

public interface ISeguimientosService
{
    Task<SeguimientoResponseDto> GetSeguimientoAsync();
}