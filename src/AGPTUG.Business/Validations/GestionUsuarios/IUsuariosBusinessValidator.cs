namespace AGPTUG.Business.Validations.GestionUsuarios;

public interface IUsuariosBusinessValidator
{
    void ValidateExists(UsuarioDetailResponseDto? usuario);
    void ValidateCreate(UsuarioCreateRequestDto request);
    void ValidatePersonIsNotStudent(bool exists);
    void ValidateCreateResult(UsuarioResponseDto? usuario);
    void ValidateUpdate(UsuarioUpdateRequestDto request);
    void ValidateUpdateResult(UsuarioResponseDto? usuario);
}
