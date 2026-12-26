
namespace AGPTUG.Business.Services.GestionUsuarios.Implementations;

public class PerfilUsuarioService : IPerfilUsuarioService
{
    private readonly IPerfilUsuarioRepository _perfilUsuarioRepository;
    private readonly IAutorizadorOperaciones _autorizador;

    public PerfilUsuarioService(
        IPerfilUsuarioRepository perfilUsuarioRepository,
        IAutorizadorOperaciones autorizador)
    {
        _perfilUsuarioRepository = perfilUsuarioRepository;
        _autorizador = autorizador;
    }

    public Task<PerfilUsuarioEditResponseDto?> GetByUsuarioIdAsync(UsuarioActor usuario)
    {
        _autorizador.Require(usuario, Modulo.PerfilPropio, Accion.Consultar);
        return _perfilUsuarioRepository.GetByUsuarioIdAsync(usuario.Id);
    }

    public Task<PerfilUsuarioDetailResponseDto?> GetDetailByUsuarioIdAsync(
    UsuarioActor actor,
    int usuarioId)
    {
        _autorizador.Require(actor, Modulo.Usuarios, Accion.Consultar);
        return _perfilUsuarioRepository.GetDetailByUsuarioIdAsync(
            usuarioId);
    }


    public Task<bool> UpdateAsync(
        UsuarioActor usuario,
        PerfilUsuarioUpdateRequestDto request)
    {
        _autorizador.Require(usuario, Modulo.PerfilPropio, Accion.Editar);
        return _perfilUsuarioRepository.UpdateAsync(usuario.Id, request);
    }

    public Task<bool> UpdatePasswordAsync(
        UsuarioActor usuario,
        PerfilUsuarioPasswordUpdateRequestDto request)
    {
        _autorizador.Require(usuario, Modulo.PerfilPropio, Accion.CambiarContrasena);
        return _perfilUsuarioRepository.UpdatePasswordAsync(
            usuario.Id,
            request);
    }
}
