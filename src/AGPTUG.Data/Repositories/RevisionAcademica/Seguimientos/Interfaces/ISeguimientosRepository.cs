namespace AGPTUG.Data.Repositories.RevisionAcademica.Seguimientos.Interfaces;

public interface ISeguimientosRepository
{
    Task<SeguimientoResponseDto> GetSeguimientoGestionAsync();
}
