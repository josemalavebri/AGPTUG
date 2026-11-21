
namespace AGPTUG.Business.Services.Implementations;

public class UsuarioService : IUsuarioService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly UsuarioBusinessValidator _usuarioBusinessValidator;

    public UsuarioService(
        IUsuarioRepository usuarioRepository,
        UsuarioBusinessValidator usuarioBusinessValidator)
    {
        _usuarioRepository = usuarioRepository;
        _usuarioBusinessValidator = usuarioBusinessValidator;
    }

    public async Task<List<UsuarioListResponseDto>> GetAllAsync()
    {
        return await _usuarioRepository.GetAllAsync();
    }

    public async Task<UsuarioByIdResponseDto?> GetByIdAsync(int id)
    {
        var usuario = await _usuarioRepository.GetByIdAsync(id);

        _usuarioBusinessValidator.ValidateExists(usuario);

        return usuario;
    }

    public async Task<UsuarioResponseDto> CreateAsync(
        UsuarioCreateRequestDto request)
    {
        _usuarioBusinessValidator.ValidateCreate(request);

        return await _usuarioRepository.CreateAsync(request);
    }

    public async Task UpdateAsync(
        int id,
        UsuarioUpdateRequestDto request)
    {
        _usuarioBusinessValidator.ValidateUpdate(request);

        var updated = await _usuarioRepository.UpdateAsync(id, request);

        _usuarioBusinessValidator.ValidateUpdateResult(updated);
    }

    public async Task DeleteAsync(int id)
    {
        var deleted = await _usuarioRepository.DeleteAsync(id);

        _usuarioBusinessValidator.ValidateDeleteResult(deleted);
    }
}
