

var builder = WebApplication.CreateBuilder(args);

// Registro de dependencias
builder.Services.AddWebServices(builder.Configuration);
builder.Services.AddBusinessServices();
builder.Services.AddDataServices(builder.Configuration);

var app = builder.Build();
app.UseWhen(
    context => !context.Request.Path.StartsWithSegments("/api"),
    branch =>
    {
        branch.UseStatusCodePagesWithReExecute("/Error/{0}");
    });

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
app.ConfigureRoutes();

app.Run();
