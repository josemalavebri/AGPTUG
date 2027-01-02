# Primer arranque de AGPTUG

Al terminar podrás abrir la aplicación y comprobar un listado con datos ficticios.

1. Instala el SDK .NET 10 y prepara una instancia de SQL Server para desarrollo.
2. Configura `ConnectionStrings__DefaultConnection` en el entorno local de la aplicación con la conexión de desarrollo. Configura `SimilarityApi__BaseUrl` con una URL HTTP o HTTPS absoluta. Web valida el formato de esa URL al arrancar.
3. Aplica las migraciones y carga datos ficticios según [Preparar la base local](../como-hacer/preparar-base-local.md). No necesitas Históricas para este recorrido.
4. Desde la raíz, restaura, compila y arranca Web. Usa la URL que indica la salida del proceso.

```powershell
dotnet restore AGPTUG.slnx
dotnet build AGPTUG.slnx
dotnet run --project src/AGPTUG.Web/AGPTUG.Web.csproj
```

Mantén las credenciales fuera del repositorio. El directorio [database](../../database) contiene scripts SQL. Revisa su propósito y destino antes de ejecutarlos sobre una base local.

## Comprueba el resultado

Inicia sesión con una cuenta local de prueba y abre Áreas de Conocimiento. Comprueba que el listado carga y cambia el orden. Si falla el arranque o la sesión, consulta el [diagnóstico local](../como-hacer/preparar-base-local.md#diagnóstico-local). Para seguir la petición entre capas, consulta [Arquitectura](../explicacion/arquitectura.md).
