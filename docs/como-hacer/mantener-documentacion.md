# Mantener la documentación

1. Identifica la necesidad con [Diátaxis](https://diataxis.fr/): aprender por práctica (tutorial), resolver una tarea (procedimiento), consultar hechos (referencia) o comprender el diseño (explicación).
2. Busca el documento responsable en el [índice](../README.md). Enlaza en vez de copiar: el contrato HTTP pertenece a su referencia, el campo de orden por listado a su tabla y el uso de componentes a la guía de frontend.
3. Contrasta los hechos con código o pruebas y enlaza las entradas relevantes. Distingue comportamiento actual de convención recomendada. Deja las tareas abiertas fuera de la documentación vigente.
4. Usa nombres descriptivos en minúsculas, con guiones y sin números de fase. Actualiza el índice y comprueba los destinos y anclas al mover o retirar archivos.

## Decide si usar una sección o un archivo

[Diátaxis](https://diataxis.fr/) clasifica por necesidad de lectura; no prescribe un archivo por tema ni una cantidad de archivos por categoría. En AGPTUG usa estas dos preguntas:

| Pregunta del lector | Tipo | Unidad para agrupar |
| --- | --- | --- |
| ¿Cómo aprendo haciendo? | Tutorial | Un recorrido con un resultado comprobable. |
| ¿Cómo termino esta tarea? | Cómo hacer | Un objetivo operativo y sus pasos. |
| ¿Qué hace o qué acepta el sistema? | Referencia | Un dominio o contrato compartido. Describe hechos; enlaza los procedimientos. |
| ¿Cómo se relacionan las partes o por qué se diseñaron así? | Explicación | Una relación, frontera o decisión de diseño. |

Usa secciones si responden al mismo objetivo y se consultan juntas. Separa cuando una parte tiene un alcance distinto o se necesita por sí sola. Si el mismo tema responde a dos necesidades, enlaza los documentos y deja cada hecho en un solo lugar. No separes por longitud solamente ni unifiques por compartir carpeta.

Por ejemplo, [Flujo de propuestas y revisión](../referencia/flujo-de-propuestas.md) describe actores y condiciones de un dominio. [Ordenamiento de listados](../referencia/ordenamiento-listados.md) describe un comportamiento transversal que incluye otros dominios. Son referencias distintas, aunque ambas mencionen propuestas.
