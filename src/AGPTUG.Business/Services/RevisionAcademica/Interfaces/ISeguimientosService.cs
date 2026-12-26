namespace AGPTUG.Business.Services.RevisionAcademica.Interfaces;

public interface ISeguimientosService
{
    Task<SeguimientoResponseDto> GetSeguimientoAsync(UsuarioActor actor);
}