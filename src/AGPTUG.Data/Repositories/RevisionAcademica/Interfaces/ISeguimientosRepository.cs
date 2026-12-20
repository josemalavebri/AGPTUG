namespace AGPTUG.Data.Repositories.RevisionAcademica.Interfaces;

public interface ISeguimientosRepository
{
    Task<SeguimientoResponseDto> GetSeguimientoGestionAsync();
}
