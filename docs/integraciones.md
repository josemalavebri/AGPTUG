# Integraciones

## Similitud

La vista de similitud se comunica con `PropuestasHistoricasHub` en `/hubs/propuestas`. Revisa los eventos y la cancelación entre la página y el hub, además del contrato de `SimilitudesApiClient` con `POST /similitudes` cuando cambie la comparación.

El servicio vive en `src/AGPTUG.Herramientas/AGPTUG.Similitud`. `main.py` define la aplicación FastAPI y los modelos de entrada. El motor usa Sentence Transformers y PyTorch. Prepara un entorno Python con FastAPI, Pydantic, Uvicorn, Sentence Transformers y PyTorch y arranca desde ese directorio.

```powershell
python -m uvicorn main:app --host 127.0.0.1 --port 8001
```

Configura Web con `SimilarityApi__BaseUrl=http://127.0.0.1:8001/`. Comprueba con datos de prueba la respuesta Python, la comunicación con Web y la presentación del resultado. La suite JavaScript simula SignalR y no ejecuta el motor.

## Propuestas históricas

`AGPTUG.Data.PropuestasHistoricas` tiene contexto, repositorio, migraciones y factoría propios. Revisa `Configurations/DatabaseConfiguration.cs` y la factoría para identificar el destino efectivo. `AGPTUG.PropuestasHistoricas.Console/Program.cs` configura el archivo de entrada y llama a `PropuestasExcelImporter`. Revisa allí la ruta y usa una hoja y una base desechables antes de ejecutar una importación. Comprueba el conteo y una consulta representativa.

## Adaptadores de documentos

`AGPTUG.Infrastructure/Excel` y `AGPTUG.Infrastructure/Word` concentran la lectura de archivos. Sigue las interfaces hasta el servicio que consume los datos. Cuando cambie la lectura, comprueba un documento válido y un caso inválido representativo con archivos de prueba.
