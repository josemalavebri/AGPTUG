using AGPTUG.Web.Hubs;

var builder = WebApplication.CreateBuilder(args);

// Registro de dependencias
builder.Services.AddWebServices(builder.Configuration);
builder.Services.AddBusinessServices();
builder.Services.AddDataServices(builder.Configuration);
builder.Services.AddPropuestasServices();

var app = builder.Build();

// 1. Manejo global de excepciones
app.UseExceptionHandler("/Error/500");

// 2. Captura y clasificación de excepciones
app.UseMiddleware<ExceptionMiddleware>();

// 3. Manejo de códigos HTTP sin contenido (MVC)
app.UseWhen(
    context => !context.Request.Path.StartsWithSegments("/api"),
    branch =>
    {
        branch.UseStatusCodePagesWithReExecute("/Error/{0}");
    });

// 4. Redirección HTTPS
app.UseHttpsRedirection();

// 5. Enrutamiento
app.UseRouting();

// 6. Archivos estáticos
app.MapStaticAssets();

// 7. Autenticación y autorización
app.UseAuthentication();
app.UseAuthorization();

// 8. Endpoints
app.MapControllers();

// 9. Rutas convencionales
app.ConfigureRoutes();


app.MapHub<TesisHub>("/tesisHub");
app.Run();