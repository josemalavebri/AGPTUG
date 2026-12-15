namespace AGPTUG.Business.Services.RevisionAcademica.Seguimientos.Interfaces;

public interface ISeguimientosService
{
    Task<SeguimientoResponseDto> GetSeguimientoAsync();
}