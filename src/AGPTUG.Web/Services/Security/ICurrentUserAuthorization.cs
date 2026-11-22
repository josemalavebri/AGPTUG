namespace AGPTUG.Web.Services.Security;

public interface ICurrentUserAuthorization
{
    Task<bool> IsAuthorizedAsync(string policy);
}