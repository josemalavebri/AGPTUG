# Desarrollo local

## Arranque

1. Instala el SDK .NET 10 y prepara una instancia de SQL Server para desarrollo. Usa Node 24 para la suite JavaScript. Para el servicio Python, consulta [Integraciones](../guias/integraciones.md).
2. Configura `ConnectionStrings__DefaultConnection` en el entorno local de la aplicación con la conexión de desarrollo. Configura `SimilarityApi__BaseUrl` con una URL HTTP o HTTPS absoluta. Web valida el formato de esa URL al arrancar.
3. Para consultas históricas, verifica el destino usado por el proyecto de propuestas históricas y prepara su esquema por separado.
4. Desde la raíz, restaura, compila y arranca Web. Usa la URL que indica la salida del proceso.

```powershell
dotnet restore AGPTUG.slnx
dotnet build AGPTUG.slnx
dotnet run --project src/AGPTUG.Web/AGPTUG.Web.csproj
```

Mantén las credenciales fuera del repositorio. El directorio [database](../../database) contiene scripts SQL. Revisa su propósito y destino antes de ejecutarlos sobre una base local.

## Migraciones del contexto principal

Usa una versión de `dotnet ef` compatible con EF Core del proyecto. La factoría de diseño lee la configuración de Web y las variables de entorno. Ejecuta desde la raíz.

```powershell
dotnet ef migrations add NombreMigracion --project src/AGPTUG.Data --startup-project src/AGPTUG.Data --context AGPTUGDbContext
```

Revisa el código de migración, el snapshot, el destino y la reversión antes de aplicar el cambio.

```powershell
dotnet ef database update --project src/AGPTUG.Data --startup-project src/AGPTUG.Data --context AGPTUGDbContext
```

El contexto histórico tiene su propia factoría y migraciones. Consulta [Integraciones](../guias/integraciones.md) para localizar ese proyecto y [Pruebas](pruebas.md) para preparar una base aislada.
