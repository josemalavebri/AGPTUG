# Escribir JavaScript en AGPTUG

Usa esta guía al crear o refactorizar JavaScript del frontend. El [detalle de propuesta](../../src/AGPTUG.Web/wwwroot/js/pages/gestionAcademica/propuestas/detallePropuestaPage.js) muestra cómo aplicar el estilo a una página con consultas, renderizado y navegación.

## Escribe el flujo de arriba abajo

1. Después de las importaciones, coloca los métodos que cuentan el flujo: inicialización, cargas y acciones. Debajo, agrupa las operaciones de apoyo por responsabilidad con comentarios breves.
2. En los coordinadores, da un nombre a cada paso que represente una tarea: preparar el contexto, leer el identificador, cargar el detalle o mostrar un aviso. Extrae los bloques que mezclan decisiones o responsabilidades. No extraigas una asignación evidente solo para acortar el método.
3. Usa bloques para las salidas tempranas. Si devuelves el resultado de una llamada, asígnalo primero a una variable y haz el `return` en su propia línea.

Por ejemplo, este fragmento de la inicialización deja visible qué ocurre cuando el identificador no es válido y qué sucede cuando sí lo es:

```js
const id = readPropuestaId(context.dom);
if (id === null) {
  showInvalidPropuestaId(context.dom);
  return { success: false, handled: true };
}

const result = await loadDetalle(context, id);
return result;
```

## Separa las responsabilidades

| Sección | Qué debe hacer |
| --- | --- |
| Coordinación | Decide qué pasos ejecutar y en qué orden. Prepara el contexto en una operación con nombre, sin esconder decisiones del flujo en callbacks largos. |
| DOM | Obtiene las referencias iniciales en el módulo `*Dom.js` del dominio. Valídalas antes de consultar servicios o registrar eventos. |
| Servicios | Consulta o guarda datos sin escribir en el DOM. Cuando una operación devuelve varios datos con significado propio, usa propiedades con nombre: el detalle y el antecedente devuelven, entre otras propiedades, `propuesta` y `piloto`. Un arreglo sí es adecuado para una colección de elementos equivalentes. |
| Renderizado | Actualiza la interfaz. Divide por partes reconocibles: en la ficha, relación con el piloto, vigencia, participantes y versiones. Mantén juntas las asignaciones sencillas que pertenecen al mismo paso. |
| Integraciones y eventos | Mantén separadas las llamadas a componentes externos y al navegador, como la navegación entre fichas por el fragmento de la URL y el ajuste de foco. |
| Utilidades | Agrupa conversiones y validaciones pequeñas. Una lectura o validación no muestra avisos ni cambia la interfaz; deja ese efecto a un método cuyo nombre lo indique. |

Usa módulos nativos, nombres en camelCase, importaciones relativas con extensión `.js` e indentación de dos espacios. Para el contrato de arranque y el tratamiento de errores, consulta el [patrón de inicialización de páginas](#patrón-de-inicialización-de-páginas).

## Registra los eventos cuando sus dependencias estén listas

El flujo decide **cuándo** registrar los eventos; `initEvent` (uno) o `initEvents` (varios) muestra **dónde** se registran. No concentres todos los eventos en el arranque de la página por uniformidad.

- **Página:** registra desde su inicialización los eventos propios de controles que ya están disponibles.
- **Componente:** deja que registre sus eventos al inicializarse. La página le entrega las referencias y los callbacks necesarios.
- **Parte opcional o dinámica:** registra sus eventos desde el flujo que la inicializa, después de preparar las referencias o los datos que necesita el manejador. Si esa parte no existe, no registres su evento.

Registra cada manejador una sola vez por ciclo de vida. Si solo recargas datos, reutiliza los eventos ya registrados. Si destruyes y vuelves a crear una parte, retira los manejadores anteriores que sigan unidos al documento o al navegador.

Pasa los callbacks a `init` junto con las dependencias y registra los eventos dentro del componente. No exportes un segundo `initEvents` para que la página complete una inicialización cuyas dependencias ya tiene. Si un evento necesita una parte que todavía no existe, regístralo desde el flujo que la prepara.

En el [detalle de propuesta](../../src/AGPTUG.Web/wwwroot/js/pages/gestionAcademica/propuestas/detallePropuestaPage.js#L115), la navegación por `hashchange` se registra desde `initFichaNavigation`, cuando ya existen la ficha principal y la del piloto antecedente. Si no hay antecedente, no se registra el evento. Los botones del acordeón usan Bootstrap y no necesitan otro manejador de la página.

## Organización de los módulos

| Archivo | Responsabilidad |
| --- | --- |
| `pages/<dominio>/<modulo>/*Page.js` | Coordinar estado, eventos, llamadas al servicio y actualización de la vista. |
| `*Dom.js` del módulo | Obtener las referencias del documento para la página y sus componentes. |
| `*Component.js` del módulo | Gestionar su estado, renderizado y eventos con las referencias recibidas. Comunicar acciones y errores mediante callbacks. |
| `components/ui/` | Compartir alertas, indicadores de carga, estados vacíos y controles reutilizables. |
| `services/<dominio>/*Service.js` | Construir la petición con `API_ROUTES` y `infrastructure/apiClient.js`. Devolver a la página los datos que consume. |

Aplica la estructura según el tipo de módulo:

- **Componente con ciclo de vida:** usa `init(dom, dependencies, onError, ...opciones)` y pasa el contexto a las operaciones públicas. Un renderizador pasivo puede omitir los argumentos finales que no usa; no necesita registrar eventos ficticios.
- **Adaptador compartido para controles repetidos:** puede recibir una raíz o un control delimitado y resolver sus selectores internos al inicializarse. Por ejemplo, el paginador local vincula un contexto a cada pie y lo reutiliza al volver a renderizar. No consultes el documento al importar ni vuelvas a registrar los eventos con cada render.
- **Integración global:** inicialízala desde el arranque de la aplicación. El indicador global de carga se comparte con el transporte; no necesita un contexto por página. **Utilidad sin ciclo de vida:** exporta sus funciones directamente, sin agregar un `init` ni un estado artificial.

## Validación de formularios

Usa `multiSelectChoices` para presentar los campos `<select multiple>` como casillas. Conserva el select como fuente de los valores y de los eventos `change`, para que el formulario y sus validaciones lean los identificadores seleccionados.

Para formularios con varias reglas, ubica las reglas básicas reutilizables en `components/ui/forms/` y la composición de campos en un archivo `*FormValidation.js` del módulo. El componente del formulario conserva el DOM, los eventos y la presentación de errores. Las comprobaciones del cliente orientan al usuario; el backend valida el envío completo.

En formularios con validación inmediata, los eventos `input` y `change` actualizan solo el campo editado: muestran su error local o `is-valid` cuando contiene un valor que cumple las reglas. Los campos opcionales vacíos permanecen neutros. Al enviar, representa todos los errores locales; después conserva la presentación de errores del servidor, incluidas las comprobaciones que requieren consultar datos persistidos.

## Implementar orden y paginación

Consulta el [comportamiento visible del listado](cambiar-frontend.md#pie-y-estado-de-paginación).

Usa `components/data/pagination.js` para representar el rango, el total filtrado y la navegación.

`components/data/sorting.js` lee la dirección, la restablece a `Desc` y permite descartar respuestas anteriores. El servicio JavaScript envía `orden` en todas las consultas de listado mediante `apiClient.getParams`.

| Modalidad | Uso actual | Responsabilidad |
| --- | --- | --- |
| Servidor | Usuarios y Propuestas Históricas | Enviar criterios, página y tamaño. SQL filtra, cuenta, ordena y aplica Skip/Take. Validar metadatos antes de sustituir filas, descartar respuestas atrasadas y consultar la última página válida si disminuye el total. |
| Local | Áreas, Ciclos, Estudiantes, Perfiles Docentes, Propuestas, Pilotos, Asignaciones, Revisiones y Revisores | Filtrar la colección completa antes de pasarla a `components/data/localPagination.js`. El componente calcula total y páginas y entrega las filas visibles al renderizador existente. |
| Varias tablas | Seguimiento | Cada tabla tiene contenedor y estado propios. Los indicadores usan la respuesta completa. |
| Selección | Asignar revisor | Cargar todas las páginas de usuarios con perfil docente en lotes de 100, aplicar la elegibilidad existente y paginar los candidatos en memoria. Conservar la selección al navegar. |
| Resultados progresivos | Similitud | Paginar en memoria y conservar página y tamaño durante las actualizaciones. Reiniciar la página al comenzar otra búsqueda. |

La adopción excluye Líneas y Sublíneas de Investigación, fichas de detalle, participantes y tablas de modales. El historial de detalle tampoco usa este componente.

El renderizado local usa `reset: true` por defecto. `reset: false` permite conservar y ajustar la página a la última válida. Tras una baja, los listados locales que usan el valor por defecto vuelven a la primera página al recargar.

## Selectores modales de formularios

Estudiantes, piloto anterior y usuario para crear un perfil docente comparten `components/ui/forms/searchSelectorModal.js`. Al abrir, limpiar o escribir menos de dos caracteres muestran hasta cinco candidatos recientes; desde dos caracteres buscan con una espera de 350 ms. El límite es de cinco resultados, sin paginación. El componente comparte carga, vacío, error, selección y descarte de respuestas atrasadas, también al cerrar. Si `onSelect` devuelve explícitamente `false`, conserva el modal abierto y permite reintentar; los callbacks que no devuelven un valor mantienen el cierre habitual.

Cada selector proporciona la consulta o filtrado del catálogo, la presentación de filas y la aplicación de la selección al formulario. Conserva sus reglas de elegibilidad antes de limitar resultados y el orden reciente de su origen. El catálogo de usuarios disponibles se ordena por fecha de creación del usuario e ID como desempate; se conserva completo para los demás consumidores del formulario.

Cuando el modal es la vía de selección, el campo del formulario es de solo lectura y muestra únicamente la selección actual. El formulario envía el identificador, no la etiqueta visible. Si la selección es opcional y editable, incluye una acción para quitarla.

Los selectores usan las referencias DOM `initial`, `loading`, `results`, `empty` y `error`, preparadas en el archivo `*Dom.js`. Presentan un buscador etiquetado con máximo de 100 caracteres, «Limpiar», un indicador de carga pequeño con texto accesible, error con `role="alert"` y «Cerrar» como acción secundaria de borde neutro. Cada adaptador valida también sus controles y destinos de selección antes de registrar eventos.

## Patrón de inicialización de páginas

Las páginas de `pages` usan inicialización explícita. Áreas de Conocimiento sigue siendo la referencia para un catálogo pequeño:

- Exporta `default { init }`. `app/main.js` llama a `init`; importar el módulo no debe consultar el DOM, crear modales ni registrar eventos.
- Obtén las referencias en el archivo `*Dom.js` desde la página. Sus métodos `init<Modulo>Dom(root)` devuelven el DOM preparado, incluidos los componentes hijos. Comprueba las referencias con `validateDom(dom)` antes de inicializar componentes o registrar eventos. La validación devuelve un booleano, sin errores ni alertas por elementos ausentes; delega también en los validadores de los componentes y comprueba las plantillas necesarias. Los parciales de modales y plantillas pueden estar fuera de `#app`.
- Escribe cada componente como un módulo con métodos a nivel del archivo, secciones comentadas y `export default { init, ...metodosPublicos }`. Su `init` recibe directamente el DOM preparado por la página, valida las referencias que necesita, crea su contexto y registra sus propios eventos. No añadas un `initDom` que solo copie referencias recibidas. Devuelve el contexto o `null` si no puede inicializarse. Los métodos públicos reciben ese contexto explícitamente.
- La página coordina los componentes desde `initComponents`. Recibe desde `init` el documento, los servicios, los mensajes y las integraciones; pasa a cada componente sus referencias, dependencias y callbacks. Los componentes funcionan sin importar la página ni acceder a su estado.
- Usa un contexto explícito con `dom`, `dependencies`, `state`, los contextos de componentes hijos y `onError`. Los componentes reciben `init(dom, dependencies, onError, ...opciones)`; sus métodos públicos reciben el contexto devuelto. Conserva los callbacks de selección y filtrado en las opciones del componente. Evita fábricas que encierren todos los métodos y copias de referencias DOM dentro del estado.
- `app/main.js` inicializa cada página una sola vez por documento. La navegación MVC carga un documento completo; las recargas de datos llaman al método de carga y no vuelven a ejecutar `init` ni a registrar eventos.
- Escribe `init` y los métodos de registro de eventos como una secuencia vertical de llamadas, comprobaciones y retornos. Extrae callbacks largos a manejadores con nombres que describan la acción. Consulta [dónde y cuándo registrar los eventos](#registra-los-eventos-cuando-sus-dependencias-estén-listas).
- Separa con comentarios las secciones de dependencias, DOM, helpers internos, renderizado, acciones, eventos e inicialización según las responsabilidades de cada archivo.
- Mantén JavaScript sin anotaciones de tipos ni comprobación de TypeScript. Los validadores devuelven booleanos; las acciones devuelven resultados que distinguen cancelación, validación, bloqueo y fallo de petición. El renderizado puede no devolver un valor.
- La página coordina servicios y callbacks; los componentes gestionan su interfaz. La recarga de datos reutiliza los manejadores ya registrados.
- Separa el fallo de una escritura del fallo de la consulta posterior. Un guardado confirmado debe cerrar el formulario; un guardado fallido debe conservar los valores y restaurar el botón.
- Los bloqueos de envíos y eliminaciones viven en el contexto y se liberan en `finally`; no son registros de inicialización ni cachés entre documentos. Los identificadores de petición permiten descartar respuestas y errores de búsquedas anteriores. Conserva las cachés de datos que requiere el módulo, como las sublíneas ya consultadas durante la visita.
- En similitud, inicializa la conexión y registra sus eventos desde la página mediante `similitudService` en Herramientas. El servicio concentra el transporte SignalR y no escribe en el DOM. El estado de resultados pertenece a esa página. Importar sus módulos no debe abrir conexiones ni acceder al DOM.

## Tratamiento compartido de errores

Consulta el [formato HTTP de los errores de validación](../referencia/contratos-y-seguridad.md#errores-de-validación).

- `main.js` prepara `errorHandlerComponent` y pasa `handleError` a `page.init`. Atiende fallos de importación, arranque y resultados fallidos sin `handled`. Una clave `data-page` desconocida se considera fallo de inicialización; las vistas públicas de error registradas en `publicPages` pueden no tener módulo.
- Cada página delega los fallos en `handleError(error, opciones)` mediante su callback `onError` y devuelve el resultado atendido. El gestor indica `handled` para evitar una segunda alerta desde `main`. La página conserva las decisiones del flujo y las confirmaciones y mensajes de éxito; los componentes reciben `onError` desde su página.
- Para guardar un formulario, pasa `renderValidation` al gestor. Solo los errores `Validation` con estado 400 o sin estado HTTP se representan como validación. `validationErrors.js` muestra los campos reconocidos y un resumen dentro del formulario para los demás; una validación atendida no genera alerta. Un estado incompatible, como 401 o 403, conserva su categoría HTTP.
- En formularios con objetos anidados, asocia la ruta JSON completa (por ejemplo, `perfilDocente.tituloTercerNivel`) al campo correspondiente para presentar el error junto al control.
- `errorMessages.js` selecciona exclusivamente mensajes de `MESSAGES` según código o estado HTTP. No muestra directamente `message` ni `userMessage`. Los detalles de errores internos, persistencia e infraestructura se sustituyen por mensajes de su categoría; un error desconocido usa `MESSAGES.ERROR.GENERIC`.
- `apiClient` conserva el error original en `cause` y añade un `userMessage` seguro para los consumidores existentes. También normaliza errores nulos, primitivos u objetos no modificables.
- Concentra los `try/catch` en llamadas al servicio, entradas de eventos e inicialización de la página. Los helpers, renders e inicializadores de componentes dejan propagar los errores; no captures únicamente para volver a lanzar. Usa retornos tempranos para validación, cancelación, acciones bloqueadas y resultados fallidos.
- En el límite que atiende un fallo interno, usa `errors.createClientError(cause)` de `infrastructure/errors.js`. Crea un `Error` con código `ClientError`, conserva la causa original y permite que el gestor muestre `MESSAGES.ERROR.GENERIC`. Los `finally` restauran el estado de envío o eliminación.
- Los eventos posteriores a `init` tienen otra pila de ejecución: sus manejadores capturan el fallo y lo comunican a la página mediante `onError`, pasando el mismo `ClientError`. Solo la página recibe `handleError` desde `main`. Cancelaciones y acciones bloqueadas devuelven resultados normales, sin alertas.
- Si falla la alerta compartida, el gestor puede usar la alerta nativa recibida desde `main` para mostrar el mensaje más genérico. El resultado distingue `handled` (error procesado) de `displayed` (mensaje presentado); si ambas alertas fallan, devuelve `displayed: false` sin volver a lanzar ni provocar otro intento desde `main`.
- Las cargas de listados comprueban el formato antes de reemplazar el estado y atienden también los fallos de renderizado. Un fallo de consulta o renderizado posterior a guardar conserva el resultado de escritura correcto y devuelve `reloaded: false`.

- Las lecturas simples suelen devolver `response.data`. Conserva los metadatos si hay paginación. Una respuesta 204 carece de cuerpo. Revisa el contrato antes de leer datos en altas y actualizaciones.
- `apiClient` centraliza la URL base, el indicador global y `error.userMessage`. Reutiliza `alertUI` y `MESSAGES` para comunicar resultados. Mantén el manejo de transporte en `infrastructure/httpClient.js`.
- Para filas dinámicas, clona el `<template>` del parcial, usa `textContent` para datos externos y limpia el contenedor antes de renderizar. Evita duplicar manejadores tras recargar la lista.
- Confirma eliminaciones. Bloquea envíos repetidos y restaura el botón en `finally`. Ante un fallo de guardado conserva los valores del formulario. Distingue un error al guardar de un error al recargar.

Consulta [Pruebas](verificar-cambios.md#javascript-navegador-y-python) para ejecutar la suite JavaScript y conocer sus límites.

## Revisa antes de entregar

- Lee el coordinador sin saltar a sus métodos auxiliares: debe quedar claro qué se prepara, qué se valida y qué se ejecuta después.
- Comprueba que los nombres anuncien sus efectos: leer, consultar y renderizar son operaciones distintas.
- Comprueba que cada evento pertenezca a la página, al componente o a la parte que lo necesita, y que una recarga no duplique su registro.
- Ejecuta las [pruebas JavaScript relacionadas](verificar-cambios.md#javascript-navegador-y-python); comprueba la carga correcta y al menos un fallo relevante. En un refactor de estilo conserva la conducta visible y el contrato de las peticiones.
