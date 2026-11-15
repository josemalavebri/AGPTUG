using AGPTUG.Web.Infra.Filters;
using AGPTUG.Web.Models.Api;
using Microsoft.AspNetCore.Mvc;

namespace AGPTUG.Web.Controllers.Base;

[ApiController]
[Route("api/[controller]")]
[ServiceFilter(typeof(ValidationModelFilter))]
public abstract class BaseApiController : ControllerBase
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

    // 200: operación exitosa con datos y paginación.
    protected IActionResult SuccessPagination<T>(
        T data,
        Pagination pagination)
    {
        return Ok(
            ApiResponse<T>.Success(
                data,
                pagination: pagination));
    }

}