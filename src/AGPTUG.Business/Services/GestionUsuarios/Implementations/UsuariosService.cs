namespace AGPTUG.Business.Services.GestionUsuarios.Implementations;

public class UsuariosService : IUsuariosService
{
    private readonly IUsuariosRepository _usuarioRepository;
    private readonly IUsuariosBusinessValidator _validator;

    public UsuariosService(
        IUsuariosRepository usuarioRepository,
        IUsuariosBusinessValidator validator)
    {
        _usuarioRepository = usuarioRepository;
        _validator = validator;
    }

    public async Task<List<UsuarioListResponseDto>> GetAllAsync()
    {
        return await _usuarioRepository.GetAllAsync();
    }

    public async Task<UsuarioDetailResponseDto?> GetByIdAsync(
        int id)
    {
        var usuario = await _usuarioRepository.GetByIdAsync(id);

        _validator.ValidateExists(usuario);

        return usuario;
    }

    public async Task<UsuarioResponseDto?> CreateAsync(
        UsuarioCreateRequestDto request)
    {
        _validator.ValidateCreate(request);

        var usuario = await _usuarioRepository.CreateAsync(request);

        _validator.ValidateCreateResult(usuario);

        return usuario;
    }

    public async Task<UsuarioResponseDto?> UpdateAsync(
        int id,
        UsuarioUpdateRequestDto request)
    {
        var usuarioExistente = await _usuarioRepository.GetByIdAsync(id);

        _validator.ValidateExists(usuarioExistente);
        _validator.ValidateUpdate(request);

        var usuarioActualizado =
            await _usuarioRepository.UpdateAsync(id, request);

        _validator.ValidateUpdateResult(usuarioActualizado);

        return usuarioActualizado;
    }

    public async Task<bool> DeleteAsync(
        int id)
    {
        var usuarioExistente = await _usuarioRepository.GetByIdAsync(id);

        _validator.ValidateExists(usuarioExistente);

        return await _usuarioRepository.DeleteAsync(id);
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _usuarioRepository.ExistsAsync(id);
    }
}