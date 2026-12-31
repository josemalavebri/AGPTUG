namespace AGPTUG.Web.Controllers.Base;

[ApiController]
[Route("api/[controller]")]
[ServiceFilter(typeof(ValidationModelFilter))]
public abstract class BaseApiController : ControllerBase
{
    protected static List<T> OrderList<T, TKey>(
        IEnumerable<T> items, EOrderDirection direction,
        Func<T, TKey> key, Func<T, int> id)
    {
        return direction == EOrderDirection.Asc
            ? items.OrderBy(key).ThenBy(id).ToList()
            : items.OrderByDescending(key).ThenByDescending(id).ToList();
    }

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
