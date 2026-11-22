namespace AGPTUG.Web.Services.Security;

public interface IHttpContextUserProvider
{
    string? GetClaim(string claimType);

    bool IsAuthenticated { get; }

    string? Name { get; }
}