# Guía de documentación

Este índice explica la función de cada documento y dónde registrar información nueva. Las guías técnicas describen patrones aplicables a varios módulos; no son un inventario de reglas particulares de cada entidad.

La [estructura de carpetas](README.md#estructura-de-carpetas) separa el mapa del sistema (`sistema/`), las reglas funcionales documentadas (`modulos/`), los patrones técnicos (`guias/`), los procedimientos de trabajo (`operacion/`), las referencias de interfaz (`visual/`) y los antecedentes (`estandarizacion/`). Mantén en la raíz de `docs/` solo el índice y esta guía de mantenimiento.

| Documento | Qué contiene | Cuándo actualizarlo |
| --- | --- | --- |
| [AGENTS.md](../AGENTS.md) | Orden de trabajo, responsabilidades por capa y comprobaciones obligatorias para agentes. | Cuando cambia el proceso de trabajo del repositorio. |
| [README.md](README.md) | Recorridos de entrada, guías por tipo de trabajo y referencias históricas. | Al añadir, retirar o cambiar el propósito de una guía. |
| [arquitectura.md](sistema/arquitectura.md) | Proyectos, dependencias y recorrido general de una operación entre capas. | Cuando cambia la estructura o la responsabilidad de un proyecto. |
| [modulos.md](sistema/modulos.md) | Dominios, módulos y puntos de entrada para localizar código. | Al añadir, mover o retirar un módulo. |
| [ordenamiento-listados.md](modulos/ordenamiento-listados.md) | Significado funcional de «Más reciente» para cada listado. | Cuando cambia el campo que determina el orden de un listado. |
| [frontend.md](guias/frontend.md) | Convenciones de Razor, JavaScript, navegación, estilos y tratamiento de errores en la interfaz. | Cuando cambia un patrón compartido del frontend. |
| [visual/guia-visual.html](visual/guia-visual.html) | Referencia visual de paleta y componentes, con datos ficticios. | Cuando se incorpora o ajusta un componente visual que debe seguir el resto de la interfaz. |
| [visual/README.md](visual/README.md) | Entrada a las referencias visuales y distinción entre guía y prototipo. | Al añadir o cambiar una referencia visual. |
| [visual/replica.html](visual/replica.html) | Prototipo histórico independiente de la aplicación. | Solo cuando se decide actualizar el prototipo; no es una vista ni documentación de contratos. |
| [backend.md](guias/backend.md) | Convenciones de API, servicios, repositorios, validación, EF Core y persistencia. | Cuando cambia un patrón técnico compartido del backend. |
| [contratos-y-seguridad.md](guias/contratos-y-seguridad.md) | Cómo revisar contratos HTTP, DTO, respuestas, permisos y alcance. | Cuando cambia una convención transversal de contratos o autorización. |
| [desarrollo-local.md](operacion/desarrollo-local.md) | Requisitos, arranque local, configuración y migraciones. | Cuando cambia un comando o paso necesario para trabajar localmente. |
| [pendientes.md](operacion/pendientes.md) | Diferencias aceptadas y verificaciones abiertas, agrupadas por tema. | Al registrar, resolver o precisar un pendiente. |
| [pruebas.md](operacion/pruebas.md) | Tipos de pruebas, entorno de ejecución y comandos de comprobación. | Cuando cambia la organización, infraestructura o forma de ejecutar pruebas. |
| [integraciones.md](guias/integraciones.md) | Servicios externos, documentos, similitud y propuestas históricas. | Cuando cambia una integración o su proceso operativo. |
| [estandarizacion/02-estandares.md](estandarizacion/02-estandares.md) | Decisiones y ejemplos de la fase de estandarización. | Solo al corregir o completar el registro de esa fase. |

## Dónde registrar una regla nueva

- **Patrón repetible entre módulos:** actualiza la guía técnica de la capa afectada. Describe la convención y el motivo; usa un módulo como referencia de navegación solo si ayuda a encontrar la implementación.
- **Regla de negocio de un módulo:** mantenla junto al código que la aplica y sus pruebas. Si necesita documentación funcional, crea una guía del módulo dentro de `docs/modulos/` y enlázala desde el índice y el mapa de módulos. No agregues reglas particulares como ejemplos sueltos a `backend.md` o `frontend.md`.
- **Contrato de un endpoint concreto:** comprueba acción, DTO, consumidor y pruebas. Si el contrato requiere una referencia estable fuera del código, descríbelo en la guía del módulo; `contratos-y-seguridad.md` conserva el procedimiento y las convenciones comunes.
- **Cambio en permisos de un recurso:** documenta el alcance y las condiciones propias en la guía del módulo, además de probar el acceso directo. Reserva `contratos-y-seguridad.md` para criterios compartidos de autorización.
- **Comando o procedimiento operativo:** actualiza `desarrollo-local.md`, `pruebas.md` o `integraciones.md`, según la operación.

Antes de editar una guía, identifica si la información explica **cómo se trabaja en varias partes del sistema** o **qué hace un módulo concreto**. En el segundo caso, usa documentación del módulo cuando haga falta y mantén la guía técnica general.
