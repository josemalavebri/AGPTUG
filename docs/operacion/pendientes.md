# Pendientes

## Paginación

Estado registrado el 31 de diciembre de 2026. El estándar vigente se describe en [Frontend](../guias/frontend.md#pie-y-estado-de-paginación).

### Conservar la página tras bajas en listados locales

**Aceptado para esta entrega.** El renderizado local vuelve por defecto a la primera página después de actualizar la colección, incluida una baja. El efecto visible es perder la posición de navegación. Los criterios y los datos filtrados siguen siendo correctos.

Usuarios e Históricas recuperan la última página válida mediante una nueva consulta al servidor. Los listados locales pueden usar `reset: false` de `localPagination.render` para conservar y ajustar la página.

Al revisar este pendiente, distinguir cambios de criterios y recargas posteriores a escrituras. Los primeros deben volver a la página 1. Para cerrarlo, comprobar una baja en página intermedia, la baja de la última fila de la última página y el resultado vacío. Verificar filtros, orden, tamaño y total.

### Comprobación visual en navegador

**Pendiente.** Falta recorrer los listados con sesión autenticada y datos de prueba.

Comprobar navegación numérica, tamaños, cero coincidencias, limpieza, teclado y ancho móvil. En Seguimiento, navegar cada tabla por separado y comprobar los indicadores. En Asignar revisor, verificar candidatos de varias páginas y conservación de la selección. En Similitud, comprobar actualizaciones progresivas, numeración y comienzo de otra búsqueda. Revisar consola y red.

### Evidencia disponible

La última revisión de implementación compiló la solución con cero errores y ejecutó 238 pruebas JavaScript aprobadas entre páginas, Áreas y Similitud. Las pruebas usan DOM simulado. La edición documental posterior se revisa mediante enlaces locales y diferencias de Git.

Actualizar este documento al resolver los pendientes y conservar la guía de frontend como referencia del comportamiento compartido.
