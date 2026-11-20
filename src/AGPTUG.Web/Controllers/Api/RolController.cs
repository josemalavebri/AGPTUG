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

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var rol = await _rolService.GetByIdAsync(id);

        return Success(rol);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        RolCreateRequestDto request)
    {
        await _rolService.CreateAsync(request);

        return SuccessNoContent();
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        RolUpdateRequestDto request)
    {
        await _rolService.UpdateAsync(id, request);

        return SuccessNoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _rolService.DeleteAsync(id);

        return SuccessNoContent();
    }
}