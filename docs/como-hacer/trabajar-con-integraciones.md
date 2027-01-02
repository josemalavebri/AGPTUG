# Integraciones

Usa esta guía para ejecutar o comprobar Similitud, la importación histórica o los adaptadores de documentos.

## Similitud

La vista de similitud se comunica con `PropuestasHistoricasHub` en `/hubs/propuestas`. Revisa los eventos y la cancelación entre la página y el hub, además del contrato de `SimilitudesApiClient` con `POST /similitudes` cuando cambie la comparación.

El servicio vive en `src/AGPTUG.Herramientas/AGPTUG.Similitud`. [main.py](../../src/AGPTUG.Herramientas/AGPTUG.Similitud/main.py) define la aplicación FastAPI y los modelos de entrada. El motor usa Sentence Transformers y PyTorch. Prepara un entorno Python con FastAPI, Pydantic, Uvicorn, Sentence Transformers y PyTorch y arranca desde ese directorio.

```powershell
python -m uvicorn main:app --host 127.0.0.1 --port 8001
```

Configura Web con `SimilarityApi__BaseUrl=http://127.0.0.1:8001/`. Comprueba con datos de prueba la respuesta Python, la comunicación con Web y la presentación del resultado. La suite JavaScript simula SignalR y no ejecuta el motor.

### Diagnóstico de Similitud

| Síntoma | Primera comprobación |
| --- | --- |
| Web rechaza la configuración al iniciar | Comprueba que `SimilarityApi__BaseUrl` sea una URL HTTP o HTTPS absoluta en el entorno del proceso. Esta validación no comprueba si Python responde. |
| Web abre, pero falla la comparación | Comprueba que FastAPI escucha en el host y puerto configurados y revisa su consola al lanzar una búsqueda. |
| El navegador no recibe resultados | Revisa la conexión a `/hubs/propuestas` en Red, la sesión y el registro de Web. Distingue la conexión SignalR de la llamada posterior a FastAPI. |

## Propuestas históricas

`AGPTUG.Data.PropuestasHistoricas` tiene contexto, repositorio, migraciones y factoría propios. Revisa `Configurations/DatabaseConfiguration.cs` y la factoría para identificar el destino efectivo. `AGPTUG.PropuestasHistoricas.Console/Program.cs` configura el archivo de entrada y llama a `PropuestasExcelImporter`. Revisa allí la ruta y usa una hoja y una base desechables antes de ejecutar una importación. Comprueba el conteo y una consulta representativa.

## Adaptadores de documentos

`AGPTUG.Infrastructure/Excel` y `AGPTUG.Infrastructure/Word` concentran la lectura de archivos. Sigue las interfaces hasta el servicio que consume los datos. Cuando cambie la lectura, comprueba un documento válido y un caso inválido representativo con archivos de prueba.
