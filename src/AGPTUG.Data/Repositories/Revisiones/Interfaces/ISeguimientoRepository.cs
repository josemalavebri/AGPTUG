
namespace AGPTUG.Data.Repositories.Interfaces;

public interface ISeguimientoRepository
{
    Task<SeguimientoResponseDto> GetSeguimientoGestionAsync();
}