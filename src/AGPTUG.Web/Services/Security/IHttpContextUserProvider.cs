namespace AGPTUG.Web.Services.Security;

public interface IHttpContextUserProvider
{
    string? GetClaim(string claimType);

    IReadOnlyList<string> GetClaims(string claimType);

    bool IsAuthenticated { get; }

    string? Name { get; }
}
