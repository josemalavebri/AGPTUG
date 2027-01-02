# Backlog de AGPTUG

## Cobertura documental

| Prioridad | Acción | Criterio de cierre |
| --- | --- | --- |
| Alta | Ampliar el [flujo de propuestas y revisión](docs/referencia/flujo-de-propuestas.md) con las reglas de ciclo vigente y los estados que muestra Seguimiento. | Distinguir estados persistidos de indicadores calculados, describir qué operaciones dependen del ciclo y enlazar las consultas, configuraciones o pruebas que respaldan cada regla. |
| Alta | Redactar un procedimiento de despliegue y recuperación cuando se confirme el entorno operativo. | Identificar cómo se publican y arrancan Web y FastAPI, quién aplica migraciones en cada contexto, cómo se comprueba una publicación y cómo se restaura o revierte en un entorno de prueba. No incluir secretos ni presentar un entorno supuesto como real. |
| Media | Completar la sección de [importación histórica](docs/como-hacer/trabajar-con-integraciones.md#propuestas-históricas) con el contrato de entrada y el tratamiento de datos. | Contrastar hojas y columnas admitidas, filas inválidas y comportamiento al repetir la importación con el importador; dejar una comprobación reproducible con un archivo ficticio y una base aislada. |
| Media | Documentar las reglas de líneas y sublíneas que afectan la selección en propuestas. | Confirmar en código y pruebas la relación con áreas, qué registros son elegibles y qué ocurre al dar de baja un catálogo referenciado. Enlazar desde el [mapa de módulos](docs/referencia/modulos.md) sin duplicar contratos HTTP. |

## Paginación

Consulta el [comportamiento vigente](docs/como-hacer/cambiar-frontend.md#pie-y-estado-de-paginación).

### Conservar la página tras bajas en listados locales

**Mejora pendiente.** El renderizado local vuelve por defecto a la primera página después de actualizar la colección, incluida una baja. El efecto visible es perder la posición de navegación. Los criterios y los datos filtrados siguen siendo correctos.

Usuarios e Históricas recuperan la última página válida mediante una nueva consulta al servidor. Los listados locales pueden usar `reset: false` de `localPagination.render` para conservar y ajustar la página.

Al revisar este pendiente, distinguir cambios de criterios y recargas posteriores a escrituras. Los primeros deben volver a la página 1. Para cerrarlo, comprobar una baja en página intermedia, la baja de la última fila de la última página y el resultado vacío. Verificar filtros, orden, tamaño y total.

### Comprobación visual en navegador

**Pendiente.** Falta recorrer los listados con sesión autenticada y datos de prueba.

Comprobar navegación numérica, tamaños, cero coincidencias, limpieza, teclado y ancho móvil. En Seguimiento, navegar cada tabla por separado y comprobar los indicadores. En Asignar revisor, verificar candidatos de varias páginas y conservación de la selección. En Similitud, comprobar actualizaciones progresivas, numeración y comienzo de otra búsqueda. Revisar consola y red.

## Detalle de propuesta

- Alinear la prueba de la ficha del piloto antecedente con el marcado y el contrato vigentes. La prueba ya fallaba antes del refactor. Cerrar cuando compruebe las versiones que consume la vista, los enlaces entre fichas y la ausencia de acciones de descarga.
- Separar la lectura del ID del aviso de validación y hacer explícita la presentación de la ficha. Cerrar cuando los métodos de lectura no escriban en el DOM, las operaciones de renderizado nombren las partes de la ficha y la carga conserve el comportamiento ante un ID inválido o un fallo del antecedente.
- Dar nombre a los datos que devuelve la consulta del antecedente. Cerrar cuando el consumidor reciba un objeto con `propuesta` y `piloto`, igual que en el detalle principal, sin depender del orden del arreglo.
