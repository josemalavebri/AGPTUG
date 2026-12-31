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

Para eliminar la base del contexto principal en desarrollo y volver a crearla desde las migraciones, comprueba primero que `ConnectionStrings__DefaultConnection` apunta a la base local correcta. El siguiente comando elimina esa base y todos sus datos:

```powershell
dotnet ef database drop --project src/AGPTUG.Data --startup-project src/AGPTUG.Data --context AGPTUGDbContext
```

El contexto histórico tiene su propia factoría y migraciones. Consulta [Integraciones](../guias/integraciones.md) para localizar ese proyecto y [Pruebas](pruebas.md) para preparar una base aislada.

## Datos de desarrollo

Tras aplicar las migraciones en una base local nueva, ejecuta primero `database/data-inserts-usuario-dev.sql` y después `database/data-inserts-flujos-academicos-dev.sql`. El segundo script crea estudiantes, un piloto anterior, propuestas del ciclo vigente, asignaciones y revisiones de prueba. Ambos usan datos ficticios y transacciones. Revisa la base de destino antes de ejecutarlos; el script de usuarios no renumera registros de cargas anteriores.

Para probar listados con más volumen, ejecuta opcionalmente [data-inserts-propuestas.sql](../../database/data-inserts-propuestas.sql). Requiere migraciones, un ciclo vigente, una carrera y una sublínea activa. Crea 20 propuestas identificadas con DEV-P20, con participantes ficticios propios, fechas, sublíneas, pilotos, auspicio docente y FCI variados. La ejecución repetida conserva los escenarios existentes del mismo ciclo. Una colisión de identidades o un cambio de ciclo cancela la carga mediante la transacción.
