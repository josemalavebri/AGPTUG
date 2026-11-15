namespace AGPTUG.Web.Controllers.Base
{
    [Authorize]
    [ResponseCache(
        NoStore = true,
        Location = ResponseCacheLocation.None)]
    public abstract class BaseViewController : Controller
    {

    }
}