
namespace AGPTUG.Data.Repositories.Revisiones.Interfaces;

public interface ISeguimientoRepository
{
    Task<SeguimientoResponseDto> GetSeguimientoGestionAsync();
}