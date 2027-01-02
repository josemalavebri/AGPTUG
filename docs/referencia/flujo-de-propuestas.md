# Flujo de propuestas y revisión

Este flujo usa el contexto académico, no el catálogo importado de propuestas históricas.

| Operación | Actor y condiciones |
| --- | --- |
| Registrar una propuesta | Administrador o Dev. Requiere un ciclo vigente; el alta crea la primera versión. |
| Editar una propuesta | Administrador o Dev. El servicio exige que la versión actual sea la primera; editar no equivale a registrar otra versión. |
| Registrar otra versión | Administrador o Dev. El repositorio incrementa el número de la versión actual y enlaza la anterior. |
| Asignar una propuesta | Coordinador o Dev. Debe existir la propuesta, no debe tener una asignación según la consulta del servicio y la cuenta seleccionada debe estar activa y tener rol Revisor. La asignación corresponde a la propuesta, no a una versión específica. |
| Registrar una revisión | Revisor asignado o Dev. La revisión identifica la asignación y una versión de la misma propuesta. El servicio rechaza versiones de otra propuesta. |
| Solicitar cambio de revisor | Revisor asignado o Dev. Verifica la misma relación de asignación y versión, registra una revisión y marca la asignación con el estado de cambio de revisor. No elige al reemplazo. |
| Consultar o añadir observaciones | Revisor asignado o Dev. La observación pertenece a una revisión; el servidor comprueba el alcance a través de su asignación. |
| Consultar seguimiento | Coordinador o Dev. |

Dev no queda limitado a la asignación propia en las operaciones de Revisiones que usan la comprobación de propietario. Consulta [Contratos y seguridad](contratos-y-seguridad.md) para la autorización HTTP común.

## Código y pruebas

- [Servicio de propuestas](../../src/AGPTUG.Business/Services/GestionAcademica/Implementations/PropuestasService.cs) y [repositorio de versiones](../../src/AGPTUG.Data/Repositories/GestionAcademica/Implementations/VersionesPropuestasRepository.cs).
- [Servicio de asignaciones](../../src/AGPTUG.Business/Services/RevisionAcademica/Implementations/AsignacionesService.cs) y [pruebas de validación](../../tests/AGPTUG.Tests/Business/Validations/AsignacionesBusinessValidatorTests.cs).
- [Controlador de revisiones](../../src/AGPTUG.Web/Controllers/Api/RevisionAcademica/RevisionesController.cs), [servicio](../../src/AGPTUG.Business/Services/RevisionAcademica/Implementations/RevisionesService.cs) y [pruebas de alcance](../../tests/AGPTUG.Tests/Business/Security/RevisionesAuthorizationTests.cs).
