# Documentación de AGPTUG

## Estructura de carpetas

```text
docs/
├── README.md                  Índice y rutas de lectura
├── guia-documentacion.md     Criterios para mantener las guías
├── sistema/                   Arquitectura y mapa de módulos
├── modulos/                   Reglas funcionales que necesitan referencia estable
├── guias/                     Patrones técnicos por capa e integraciones
├── operacion/                 Arranque local y pruebas
├── visual/                    Guía visual y prototipo histórico
└── estandarizacion/           Documentos de una fase anterior
```

Las reglas funcionales de un módulo que necesiten una referencia estable pueden incorporarse en `docs/modulos/`, enlazadas desde el [mapa de módulos](sistema/modulos.md). No crees esa carpeta para reglas que ya quedan claras en código y pruebas.

## Para empezar

1. [Desarrollo local](operacion/desarrollo-local.md): preparar el entorno y ejecutar la aplicación.
2. [Arquitectura](sistema/arquitectura.md): entender los proyectos y el recorrido entre capas.
3. [Mapa de módulos](sistema/modulos.md): localizar el dominio y sus puntos de entrada.
4. [Pruebas](operacion/pruebas.md): elegir y ejecutar las comprobaciones.

Los listados de gestión tienen una [referencia de criterios de ordenamiento](modulos/ordenamiento-listados.md).

## Para cambiar una funcionalidad

Sigue el módulo en el [mapa de módulos](sistema/modulos.md) y consulta las guías de las capas afectadas. Para cambios de punta a punta, lee [frontend](guias/frontend.md) y [backend](guias/backend.md); si cambian rutas, DTO, respuestas o permisos, añade [contratos y seguridad](guias/contratos-y-seguridad.md).

| Trabajo | Guía |
| --- | --- |
| Interfaz MVC, Razor, JavaScript, navegación y estilos | [Frontend](guias/frontend.md) y [referencias visuales](visual/README.md) |
| API, servicios, validaciones y persistencia | [Backend](guias/backend.md) |
| Rutas, DTO, respuestas, permisos y alcance | [Contratos y seguridad](guias/contratos-y-seguridad.md) |
| Similitud, documentos y propuestas históricas | [Integraciones](guias/integraciones.md) |

## Para mantener la documentación

La [guía de documentación](guia-documentacion.md) indica qué corresponde a cada archivo y cuándo actualizarlo. Las instrucciones de trabajo están en [AGENTS.md](../AGENTS.md).

## Referencias históricas

Los [estándares](estandarizacion/02-estandares.md) y el [plan de refactorización](estandarizacion/03-plan-refactorizacion.md) registran una fase anterior. Para implementar cambios, contrasta sus estados con el código y las guías actuales. La [réplica visual](visual/replica.html) es también un prototipo histórico, no una vista vigente.
