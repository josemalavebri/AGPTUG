# Preparar la base local

Usa este procedimiento con un entorno configurado según el [primer arranque](../tutoriales/primer-arranque.md).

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

El contexto histórico tiene su propia factoría y migraciones. Consulta [Integraciones](trabajar-con-integraciones.md) para localizar ese proyecto y [Pruebas](verificar-cambios.md) para preparar una base aislada.

## Datos de desarrollo

Tras aplicar las migraciones en una base local nueva, ejecuta primero `database/data-inserts-usuario-dev.sql` y después `database/data-inserts-flujos-academicos-dev.sql`. El segundo script crea estudiantes, un piloto anterior, propuestas del ciclo vigente, asignaciones y revisiones de prueba. Ambos usan datos ficticios y transacciones. Revisa la base de destino antes de ejecutarlos; el script de usuarios no renumera registros de cargas anteriores.

Para probar listados con más volumen, ejecuta opcionalmente [data-inserts-propuestas.sql](../../database/data-inserts-propuestas.sql). Requiere migraciones, un ciclo vigente, una carrera y una sublínea activa. Crea 20 propuestas identificadas con DEV-P20, con participantes ficticios propios, fechas, sublíneas, pilotos, auspicio docente y FCI variados. La ejecución repetida conserva los escenarios existentes del mismo ciclo. Una colisión de identidades o un cambio de ciclo cancela la carga mediante la transacción.

## Diagnóstico local

| Síntoma | Primera comprobación |
| --- | --- |
| Web o EF no conecta a SQL Server | Comprueba que la instancia esté iniciada y que `ConnectionStrings__DefaultConnection` esté disponible en el entorno del proceso. Verifica servidor, catálogo y acceso sin copiar la cadena en informes. |
| Falta una tabla o columna | Confirma que aplicaste las migraciones al catálogo que usa el proceso y con el contexto correcto. |
| La cuenta de prueba no inicia sesión | Verifica que el script de usuarios terminó en la base que usa Web, y que la cuenta y la persona siguen activas. |
| El inicio falla por la URL de Similitud | Consulta el [diagnóstico de Similitud](trabajar-con-integraciones.md#diagnóstico-de-similitud). |
