public interface ICurrentUserAuthorization
{
    Task<bool> IsAuthorizedAsync(string policy);
}