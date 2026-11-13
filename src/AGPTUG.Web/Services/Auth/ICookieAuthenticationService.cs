public interface ICookieAuthenticationService
{
    Task SignInAsync(string token);
    Task SignOutAsync();
}