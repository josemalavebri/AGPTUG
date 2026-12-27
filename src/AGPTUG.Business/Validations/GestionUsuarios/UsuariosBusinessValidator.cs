namespace AGPTUG.Business.Validations.GestionUsuarios;

public class UsuariosBusinessValidator : IUsuariosBusinessValidator
{
    public void ValidateExists(UsuarioDetailResponseDto? usuario)
    {
        // Validar que el usuario exista.
    }

    public void ValidateCreate(UsuarioCreateRequestDto request)
    {
        // Validar los datos de creación.
        // Validar cédula, correo personal, contraseña y roles.
    }

    public void ValidatePersonIsNotStudent(bool exists)
    {
        if (exists)
            throw new BusinessException(ErrorCode.Conflict,
                "Una persona registrada como estudiante no puede tener una cuenta de usuario.");
    }

    public void ValidateCreateResult(UsuarioResponseDto? usuario)
    {
        // Validar el resultado de la creación.
    }

    public void ValidateUpdate(UsuarioUpdateRequestDto request)
    {
        // Validar los datos de actualización.
    }

    public void ValidateUpdateResult(UsuarioResponseDto? usuario)
    {
        // Validar el resultado de la actualización.
    }
}
