/* namespace AGPTUG.Business.Validations;

public class RolBusinessValidator
{
    public void ValidateCreate(RolCreateRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Nombre))
        {
            throw new BusinessException(
                ErrorCode.Validation,
                "El nombre del rol es obligatorio."
            );
        }
    }

    public void ValidateUpdate(RolUpdateRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Nombre))
        {
            throw new BusinessException(
                ErrorCode.Validation,
                "El nombre del rol es obligatorio."
            );
        }
    }

    public void ValidateExists(RolByIdResponseDto? rol, int id)
    {
        if (rol is null)
        {
            throw new BusinessException(
                ErrorCode.NotFound,
                $"No se encontró el rol con ID {id}."
            );
        }
    }

    public void ValidateUpdateResult(bool resultado, int id)
    {
        if (!resultado)
        {
            throw new BusinessException(
                ErrorCode.NotFound,
                $"No se pudo actualizar el rol con ID {id}."
            );
        }
    }

    public void ValidateDeleteResult(bool resultado, int id)
    {
        if (!resultado)
        {
            throw new BusinessException(
                ErrorCode.NotFound,
                $"No se pudo eliminar el rol con ID {id}."
            );
        }
    }
} */