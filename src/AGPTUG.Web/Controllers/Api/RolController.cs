
namespace AGPTUG.Web.Controllers.Api;

[Authorize]
public class RolController : BaseApiController
{
    private readonly IRolService _rolService;

    public RolController(IRolService rolService)
    {
        _rolService = rolService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var roles = await _rolService.GetAllAsync();

        return Success(roles);
    }
}
