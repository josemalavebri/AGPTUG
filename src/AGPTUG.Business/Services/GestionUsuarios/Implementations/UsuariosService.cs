using AGPTUG.Business.Common.Extensions;

namespace AGPTUG.Business.Services.GestionUsuarios.Implementations;

public class UsuariosService : IUsuariosService
{
    private readonly IUsuariosRepository _usuarioRepository;
    private readonly IUsuariosBusinessValidator _validator;
    private readonly IEstudiantesRepository _estudianteRepository;

    public UsuariosService(
        IUsuariosRepository usuarioRepository,
        IUsuariosBusinessValidator validator,
        IEstudiantesRepository estudianteRepository)
    {
        _usuarioRepository = usuarioRepository;
        _validator = validator;
        _estudianteRepository = estudianteRepository;
    }

    public async Task<List<UsuarioListResponseDto>> GetAllAsync()
    {
        return await _usuarioRepository.GetAllAsync();
    }

    public async Task<UsuarioDetailResponseDto?> GetByIdAsync(
        int id)
    {
        return (await _usuarioRepository.GetByIdAsync(id))
            .EnsureFound("El usuario no existe.");
    }

    public async Task<UsuarioResponseDto?> CreateAsync(
        UsuarioCreateRequestDto request)
    {
        _validator.ValidateCreate(request);
        _validator.ValidatePersonIsNotStudent(
            await _estudianteRepository.ExistsByCedulaAsync(request.Cedula));

        var usuario = await _usuarioRepository.CreateAsync(request);

        return usuario.EnsureFound("No se pudo crear el usuario.");
    }

    public async Task<UsuarioResponseDto?> UpdateAsync(
        int id,
        UsuarioUpdateRequestDto request)
    {
        var usuarioExistente = await _usuarioRepository.GetByIdAsync(id);

        usuarioExistente.EnsureFound("El usuario no existe.");
        _validator.ValidateUpdate(request);

        var usuarioActualizado =
            await _usuarioRepository.UpdateAsync(id, request);

        return usuarioActualizado.EnsureFound("El usuario no existe.");
    }

    public async Task<bool> DeleteAsync(
        int id)
    {
        var usuarioExistente = await _usuarioRepository.GetByIdAsync(id);

        usuarioExistente.EnsureFound("El usuario no existe.");
        var eliminado = await _usuarioRepository.DeleteAsync(id);
        eliminado.Ensure(ErrorCode.NotFound, "El usuario no existe.");
        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _usuarioRepository.ExistsAsync(id);
    }
}
