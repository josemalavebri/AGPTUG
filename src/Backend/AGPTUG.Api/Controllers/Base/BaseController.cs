using Microsoft.AspNetCore.Mvc;
using AGPTUG.Api.Models.Api;

namespace AGPTUG.Api.Controllers.Base;

[ApiController]
[Route("api/[controller]")]
public abstract class BaseController : ControllerBase
{
    // 204: operación exitosa sin contenido.
    protected IActionResult SuccessNoContent()
    {
        return NoContent();
    }

    // 201: recurso creado sin devolver datos.
    protected IActionResult SuccessCreate()
    {
        return StatusCode(StatusCodes.Status201Created);
    }

    // 201: recurso creado devolviendo datos.
    protected IActionResult SuccessCreate<T>(T data)
    {
        return StatusCode(
            StatusCodes.Status201Created,
            ApiResponse<T>.Success(data));
    }

    // 200: operación exitosa con datos.
    protected IActionResult Success<T>(T data)
    {
        return Ok(
            ApiResponse<T>.Success(data));
    }

    // 200: operación exitosa con paginación.
    protected IActionResult SuccessPagination<T>(
        T data,
        Pagination pagination)
    {
        return Ok(
            ApiResponse<T>.Success(
                data,
                pagination: pagination));
    }

    // 200: operación exitosa con token.
    protected IActionResult SuccessToken<T>(
        T data,
        string token)
    {
        return Ok(
            ApiResponse<T>.Success(
                data,
                token: token));
    }
}