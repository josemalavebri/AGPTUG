namespace AGPTUG.Business.Services.Interfaces;

public interface ISeguimientoService
{
    Task<SeguimientoResponseDto> GetSeguimientoAsync();
}