namespace AGPTUG.Business.Validations.GestionUsuarios;

public interface IUsuariosBusinessValidator
{
    void ValidateExists(UsuarioDetailResponseDto? usuario);
    void ValidateCreate(UsuarioCreateRequestDto request);
    void ValidateCreateUniqueness(bool cedulaUsuario, bool cedulaEstudiante,
        bool correoPersonal, bool correoInstitucional);
    IReadOnlyDictionary<string, string[]> GetCreateUniquenessErrors(bool cedulaUsuario,
        bool cedulaEstudiante, bool correoPersonal, bool correoInstitucional);
    void ValidateCreateResult(UsuarioResponseDto? usuario);
    void ValidateUpdate(UsuarioUpdateRequestDto request);
    void ValidateUpdateResult(UsuarioResponseDto? usuario);
}
