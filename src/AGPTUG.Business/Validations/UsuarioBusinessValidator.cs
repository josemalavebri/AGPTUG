namespace AGPTUG.Business.Validations;

public class UsuarioBusinessValidator
{
    public void ValidateExists(UsuarioByIdResponseDto? usuario)
    {
        if (usuario is null)
        {
            throw new BusinessException(
                ErrorCode.NotFound,
                "No se encontró el usuario solicitado.");
        }
    }

    public void ValidateCreate(UsuarioCreateRequestDto request)
    {
        // Validaciones de datos de creación.
    }

    public void ValidateUpdate(UsuarioUpdateRequestDto request)
    {
        // Validaciones de datos de actualización.
    }

    public void ValidateUpdateResult(bool updated)
    {
        if (!updated)
        {
            throw new BusinessException(
                ErrorCode.NotFound,
                "No se encontró el usuario solicitado.");
        }
    }

    public void ValidateDeleteResult(bool deleted)
    {
        if (!deleted)
        {
            throw new BusinessException(
                ErrorCode.NotFound,
                "No se encontró el usuario solicitado.");
        }
    }
}
