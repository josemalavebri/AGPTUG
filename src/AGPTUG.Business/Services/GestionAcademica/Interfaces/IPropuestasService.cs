namespace AGPTUG.Business.Services.GestionAcademica.Interfaces;

public interface IPropuestasService
{
    Task<List<PropuestaListResponseDto>> GetAllAsync(UsuarioActor actor,
        PropuestaQueryDto query);

    Task<PropuestaDetailResponseDto?> GetByIdAsync(UsuarioActor actor,
        int id);

    Task<PropuestaResponseDto?> CreateAsync(UsuarioActor actor,
        PropuestaCreateRequestDto request);

    Task<bool> UpdateAsync(UsuarioActor actor,
        int id, PropuestaUpdateRequestDto request);

    Task<bool> DeleteAsync(UsuarioActor actor,
        int id);

    Task<bool> ExistsAsync(int id);
}
