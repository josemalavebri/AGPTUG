[ApiController]
[Route("api/TestError")]
[AllowAnonymous]
public class ApiErrorTestController : ControllerBase
{
    [HttpGet("Exception")]
    public IActionResult Exception()
    {
        throw new InvalidOperationException(
            "Excepción de prueba API");
    }
}