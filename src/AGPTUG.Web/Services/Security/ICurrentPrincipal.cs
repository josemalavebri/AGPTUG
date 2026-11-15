namespace AGPTUG.Web.Services.Security;

public interface ICurrentPrincipal
{
    ClaimsPrincipal User { get; }
}