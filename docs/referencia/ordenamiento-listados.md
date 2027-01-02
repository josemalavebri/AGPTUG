# Criterio de «Más reciente» en los listados

El selector «Ordenar por» invierte el mismo criterio entre `Desc` («Más reciente») y `Asc` («Más antiguo»). Cuando varios registros comparten la fecha, el ID desempata en el mismo sentido. Los listados sin una fecha fiable o disponible usan el ID como criterio principal.

| Listado | Criterio principal |
| --- | --- |
| Usuarios | Fecha de creación |
| Áreas de conocimiento | ID |
| Líneas de investigación | ID de la línea; no ordena las sublíneas internas |
| Perfiles docentes | ID |
| Estudiantes | ID |
| Ciclos académicos | Fecha de inicio del ciclo |
| Pilotos | Fecha de creación |
| Propuestas | Fecha de registro |
| Asignaciones | Fecha de asignación |
| Revisiones generales | Fecha de revisión |
| Revisiones del usuario | Fecha de asignación mostrada en el listado |
| Revisores | ID |
| Propuestas históricas | ID del registro importado |

En propuestas históricas, la fecha de ingreso a biblioteca está almacenada como texto importado y puede no tener un formato uniforme. Por eso «Más reciente» significa ID importado más alto, **no** necesariamente la fecha de ingreso más nueva. Cambiarlo a orden cronológico requiere normalizar esa fecha antes de usarla en la consulta paginada.
