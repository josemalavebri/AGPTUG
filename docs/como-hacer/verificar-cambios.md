# Pruebas de AGPTUG

La solución incluye pruebas unitarias e integración .NET. Las pruebas JavaScript se ejecutan por separado.

## Proyectos

- `AGPTUG.Tests`: unidad. Prueba reglas FluentValidation, validadores de negocio y lógica aislada. No accede a SQL Server ni levanta la aplicación.
- `AGPTUG.Tests.Integration`: integración. Prueba persistencia, configuración de EF Core y contratos HTTP con `WebApplicationFactory`.

Organiza los archivos por capa y módulo, manteniendo la ruta del dominio de producción:

```text
AGPTUG.Tests/
├── Business/
│   └── GestionUsuarios/...
└── Web/
    └── Validations/
        └── GestionAcademica/...

AGPTUG.Tests.Integration/
├── Api/
│   └── GestionInvestigacion/...
└── Data/
    └── GestionAcademica/...
```

Nombra las clases `<ClaseProbada>Tests` y los casos `Metodo_CuandoCondicion_ResultadoEsperado`. Cada caso usa Arrange, Act y Assert, prepara sus propios datos y verifica comportamiento observable.

Las pruebas de persistencia que dependan de SQL Server deben usar una base de datos aislada de pruebas. La cadena se proporciona fuera del repositorio mediante `AGPTUG_TEST_CONNECTION_STRING`; nunca se usa una base de desarrollo o producción. No reemplaces SQL Server por EF Core InMemory para comprobar índices, restricciones, transacciones o traducción de consultas.

## Ejecución

```powershell
dotnet test tests/AGPTUG.Tests/AGPTUG.Tests.csproj
dotnet test tests/AGPTUG.Tests.Integration/AGPTUG.Tests.Integration.csproj
```

Para un cambio localizado, añade `--filter 'FullyQualifiedName~NombreDeClase'` al comando del proyecto correspondiente.

Las pruebas HTTP de `AGPTUG.Tests.Integration/Api` arrancan la aplicación real con `WebApplicationFactory`. Comprueban el filtro automático, el middleware de errores, el contrato JSON y la autenticación por cookies. Áreas de Conocimiento utiliza un doble de servicio que cuenta las escrituras, para comprobar que una petición inválida no llega al servicio. No se accede a SQL Server ni a la API de similitud.

`ContractProbeController` solo se registra desde la factoría de pruebas. Permite emitir cookies de prueba y comprobar la política `SoloAdministrador` sin depender de credenciales o reglas de negocio. Este controlador no forma parte del ensamblado de producción. Sus pruebas verifican la política y los eventos de cookies; no constituyen una auditoría de los permisos de todos los endpoints de producción.

Revisa los casos del módulo para conocer la cobertura efectiva.

## Persistencia con SQL Server

Usa la suite de persistencia para cambios que dependan de SQL Server: traducción de consultas, restricciones, migraciones o transacciones.

En Windows se usa por defecto `(localdb)\MSSQLLocalDB`. Para otro servidor configura `AGPTUG_TEST_CONNECTION_STRING` fuera del repositorio con una cuenta que pueda crear y eliminar bases de pruebas. La fixture siempre sustituye el catálogo de esa cadena por `AGPTUG_Tests_<GUID>` y vacía cualquier archivo adjunto. Aplica las migraciones desde cero y elimina exclusivamente su propio catálogo al terminar; no utiliza el catálogo recibido en la variable. Una interrupción abrupta del proceso puede dejar una base temporal que deba limpiarse manualmente.

```powershell
# Solo persistencia (requiere SQL Server o LocalDB)
dotnet test tests/AGPTUG.Tests.Integration/AGPTUG.Tests.Integration.csproj --filter Category=Persistence

# Solo HTTP (sin SQL Server)
dotnet test tests/AGPTUG.Tests.Integration/AGPTUG.Tests.Integration.csproj --filter 'Category!=Persistence'
```

La fixture también crea un catálogo independiente `AGPTUG_Tests_<GUID>_Historicas` para las migraciones y consultas de propuestas históricas, y lo elimina al finalizar. Cada escenario crea sus propios registros; las comprobaciones sobre datos globales usan transacciones revertidas para no depender del orden de ejecución.

## JavaScript, navegador y Python

Desde la raíz, con Node 24:

```powershell
node --experimental-vm-modules --test "tests/JavaScript/*.test.cjs"
```

La suite comprueba páginas con DOM simulado, transporte, errores, sesión y SignalR simulado. Para cambios de Razor, estilos o navegación revisa también en navegador la consola, la red, el flujo correcto y la recuperación ante un fallo relevante. Para cambios del motor Python ejecuta el flujo afectado con una entrada conocida. Consulta [Frontend](cambiar-frontend.md) e [Integraciones](trabajar-con-integraciones.md).
