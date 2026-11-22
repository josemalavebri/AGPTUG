namespace AGPTUG.Web.Controllers.View;

[AllowAnonymous]
public class ErrorTestController : BaseViewController
{
    [HttpGet("TestError/Exception")]
    public IActionResult Exception()
    {
        throw new InvalidOperationException(
            "Excepción de prueba MVC");
    }

    [HttpGet("TestError/NotFound")]
    public IActionResult NotFoundTest()
    {
        return NotFound();
    }

    [HttpGet("TestError/ApiException")]
    public IActionResult ApiException()
    {
        throw new InvalidOperationException(
            "Excepción de prueba API");
    }
}
