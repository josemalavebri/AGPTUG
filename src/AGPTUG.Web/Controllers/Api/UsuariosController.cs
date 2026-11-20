namespace AGPTUG.Web.Controllers.Api;

[Authorize]
public class UsuariosController : BaseApiController
{
    private readonly IUsuarioService _usuarioService;

    public UsuariosController(IUsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var usuarios = await _usuarioService.GetAllAsync();

        return Success(usuarios);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var usuario = await _usuarioService.GetByIdAsync(id);

        return Success(usuario);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        UsuarioCreateRequestDto request)
    {
        await _usuarioService.CreateAsync(request);

        return SuccessNoContent();
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        UsuarioUpdateRequestDto request)
    {
        await _usuarioService.UpdateAsync(id, request);

        return SuccessNoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _usuarioService.DeleteAsync(id);

        return SuccessNoContent();
    }
}
