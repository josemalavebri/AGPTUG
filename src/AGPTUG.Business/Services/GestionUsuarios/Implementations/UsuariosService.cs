namespace AGPTUG.Business.Services.GestionUsuarios.Implementations;

public class UsuariosService : IUsuariosService
{
    private readonly IAutorizadorOperaciones _autorizador;
    private readonly IUsuariosRepository _usuarioRepository;
    private readonly IUsuariosBusinessValidator _validator;

    public UsuariosService(
        IUsuariosRepository usuarioRepository,
        IUsuariosBusinessValidator validator,
        IAutorizadorOperaciones autorizador)
    {
        _autorizador = autorizador;
        _usuarioRepository = usuarioRepository;
        _validator = validator;
    }

    public async Task<List<UsuarioListResponseDto>> GetAllAsync(UsuarioActor actor)
    {
        _autorizador.Require(actor, Modulo.Usuarios, Accion.Consultar);
        return await _usuarioRepository.GetAllAsync();
    }

    public async Task<UsuarioDetailResponseDto?> GetByIdAsync(
        UsuarioActor actor,
        int id)
    {
        _autorizador.Require(actor, Modulo.Usuarios, Accion.Consultar);
        var usuario = await _usuarioRepository.GetByIdAsync(id);

        _validator.ValidateExists(usuario);

        return usuario;
    }

    public async Task<UsuarioResponseDto?> CreateAsync(
        UsuarioActor actor,
        UsuarioCreateRequestDto request)
    {
        _autorizador.Require(actor, Modulo.Usuarios, Accion.Crear);
        _validator.ValidateCreate(request);

        var usuario = await _usuarioRepository.CreateAsync(request);

        _validator.ValidateCreateResult(usuario);

        return usuario;
    }

    public async Task<UsuarioResponseDto?> UpdateAsync(
        UsuarioActor actor,
        int id,
        UsuarioUpdateRequestDto request)
    {
        _autorizador.Require(actor, Modulo.Usuarios, Accion.Editar);
        var usuarioExistente = await _usuarioRepository.GetByIdAsync(id);

        _validator.ValidateExists(usuarioExistente);
        _validator.ValidateUpdate(request);

        var usuarioActualizado =
            await _usuarioRepository.UpdateAsync(id, request);

        _validator.ValidateUpdateResult(usuarioActualizado);

        return usuarioActualizado;
    }

    public async Task<bool> DeleteAsync(
        UsuarioActor actor,
        int id)
    {
        _autorizador.Require(actor, Modulo.Usuarios, Accion.Eliminar);
        var usuarioExistente = await _usuarioRepository.GetByIdAsync(id);

        _validator.ValidateExists(usuarioExistente);

        return await _usuarioRepository.DeleteAsync(id);
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _usuarioRepository.ExistsAsync(id);
    }
}