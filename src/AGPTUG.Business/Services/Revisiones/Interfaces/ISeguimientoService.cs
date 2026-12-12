namespace AGPTUG.Business.Services.Revisiones.Interfaces;

public interface ISeguimientoService
{
    Task<SeguimientoResponseDto> GetSeguimientoAsync();
}