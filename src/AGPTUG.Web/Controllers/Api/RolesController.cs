namespace AGPTUG.Web.Controllers.Api;

[Authorize]
public class RolesController : BaseApiController
{
    private readonly IRolService _rolService;

    public RolesController(IRolService rolService)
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
