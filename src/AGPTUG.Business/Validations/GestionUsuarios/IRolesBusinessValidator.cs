namespace AGPTUG.Business.Validations.GestionUsuarios;

public interface IRolesBusinessValidator
{
    void ValidateExists(UsuarioRolResponseDto? rol);
}
