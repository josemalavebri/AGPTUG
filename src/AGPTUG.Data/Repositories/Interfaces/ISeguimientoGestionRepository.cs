
namespace AGPTUG.Data.Repositories.Interfaces;

public interface ISeguimientoGestionRepository
{
    Task<SeguimientoGestionResponseDto> GetSeguimientoGestionAsync();
}