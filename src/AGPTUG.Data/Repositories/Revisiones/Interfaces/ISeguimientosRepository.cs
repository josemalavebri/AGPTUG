namespace AGPTUG.Data.Repositories.Revisiones.Interfaces;

public interface ISeguimientosRepository
{
    Task<SeguimientoResponseDto> GetSeguimientoGestionAsync();
}
