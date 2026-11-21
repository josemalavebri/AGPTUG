

var builder = WebApplication.CreateBuilder(args);

// Registro de dependencias
builder.Services.AddWebServices(builder.Configuration);
builder.Services.AddBusinessServices();
builder.Services.AddDataServices(builder.Configuration);

var app = builder.Build();

// Configuración de errores
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Pipeline HTTP
app.UseHttpsRedirection();

// Manejo global de excepciones
app.UseMiddleware<ExceptionMiddleware>();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Archivos estáticos
app.MapStaticAssets();

// Controladores con rutas por atributos
app.MapControllers();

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

app.Run();
