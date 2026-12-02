namespace AGPTUG.Business.Services.Interfaces;

public interface IEstadoRevisionService
{
    Task<List<EstadoRevisionListResponseDto>> GetAllAsync();
}
