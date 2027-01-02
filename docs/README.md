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

Las reglas funcionales que necesitan una referencia estable viven en `docs/modulos/` y se enlazan desde el [mapa de módulos](sistema/modulos.md).

## Para empezar

1. [Desarrollo local](operacion/desarrollo-local.md): preparar el entorno y ejecutar la aplicación.
2. [Arquitectura](sistema/arquitectura.md): entender los proyectos y el recorrido entre capas.
3. [Mapa de módulos](sistema/modulos.md): localizar el dominio y sus puntos de entrada.
4. [Pruebas](operacion/pruebas.md): elegir y ejecutar las comprobaciones.

Los listados de gestión tienen una [referencia de criterios de ordenamiento](modulos/ordenamiento-listados.md).
Los accesos de Usuarios y Perfil Docente se detallan en [Gestión de usuarios](modulos/gestion-usuarios.md).

## Para cambiar una funcionalidad

Sigue el módulo en el [mapa de módulos](sistema/modulos.md) y consulta las guías de las capas afectadas. Para cambios de punta a punta, lee [frontend](guias/frontend.md) y [backend](guias/backend.md); si cambian rutas, DTO, respuestas o permisos, añade [contratos y seguridad](guias/contratos-y-seguridad.md).

| Trabajo | Guía |
| --- | --- |
| Interfaz MVC, Razor, JavaScript, navegación y estilos | [Frontend](guias/frontend.md) y [referencias visuales](visual/README.md) |
| API, servicios, validaciones y persistencia | [Backend](guias/backend.md) |
| Rutas, DTO, respuestas, permisos y alcance | [Contratos y seguridad](guias/contratos-y-seguridad.md) |
| Similitud, documentos y propuestas históricas | [Integraciones](guias/integraciones.md) |

Los [pendientes de paginación](operacion/pendientes.md#paginación) registran la diferencia aceptada tras bajas y la comprobación visual abierta. El estándar está en [Frontend](guias/frontend.md#pie-y-estado-de-paginación).

## Para mantener la documentación

La [guía de documentación](guia-documentacion.md) indica qué corresponde a cada archivo y cuándo actualizarlo. Las instrucciones de trabajo están en [AGENTS.md](../AGENTS.md).

## Referencias históricas

Los [estándares de una fase anterior](estandarizacion/02-estandares.md) se conservan como antecedente, no como guía de implementación vigente. La [réplica visual](visual/replica.html) es también un prototipo histórico, no una vista vigente.
