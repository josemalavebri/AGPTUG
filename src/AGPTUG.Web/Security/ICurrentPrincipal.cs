using System.Security.Claims;

namespace AGPTUG.Web.Security;

public interface ICurrentPrincipal
{
    ClaimsPrincipal User { get; }
}