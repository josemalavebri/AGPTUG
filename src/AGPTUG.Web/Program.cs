// PROGRAM WEB
using AGPTUG.Web;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddWebServices(builder.Configuration);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllerRoute(
    name: "error",
    pattern: "Error/{statusCode}",
    defaults: new
    {
        controller = "Error",
        action = "Index"
    });

app.MapControllerRoute(
    name: "root",
    pattern: "",
    defaults: new
    {
        controller = "Home",
        action = "Index"
    });

app.MapControllerRoute(
    name: "auth",
    pattern: "Auth/{action=Login}",
    defaults: new
    {
        controller = "Account"
    });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
