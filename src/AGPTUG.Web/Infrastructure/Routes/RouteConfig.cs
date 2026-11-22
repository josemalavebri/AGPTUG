namespace AGPTUG.Web.Infrastructure.Routes;

public static class RouteConfig
{
    public static void ConfigureRoutes(this IEndpointRouteBuilder app)
    {
        // Ruta para errores
        app.MapControllerRoute(
            name: "error",
            pattern: "Error/{statusCode:int}",
            defaults: new
            {
                controller = "Error",
                action = "Index"
            });

        // Ruta de autenticación
        app.MapControllerRoute(
            name: "auth",
            pattern: "Auth/{action=Login}",
            defaults: new
            {
                controller = "Account"
            });

        // Ruta convencional predeterminada
        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets();
    }
}
