using AGPTUG.Models.Usuarios.Request;
using AGPTUG.Models.Usuarios.Response;

namespace AGPTUG.Business.Validations;

public class UsuarioBusinessValidator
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