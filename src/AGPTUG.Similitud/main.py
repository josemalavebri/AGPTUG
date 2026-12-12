from fastapi import FastAPI
from pydantic import BaseModel
from time import perf_counter

from similarity_engine import SimilarityEngine
from api_semantica import procesar_similitudes


app = FastAPI(
    title="Similarity Service",
    version="2.0.0"
)


# ============================================================
# ENGINE MINILM
# ============================================================

fast_engine = SimilarityEngine(
    model_name="all-MiniLM-L6-v2",
    batch_size=32,
    threshold=0.60
)


# ============================================================
# REQUEST
# ============================================================

class SimilarityRequest(BaseModel):

    textoBase: str
    textos: list[str]


# ============================================================
# ENDPOINT
# ============================================================

@app.post("/similitudes")
async def calcular_similitudes(
    data: SimilarityRequest
):

    tiempo_total = perf_counter()

    # ========================================================
    # MINILM
    # ========================================================

    inicio_minilm = perf_counter()

    candidatos = fast_engine.compare(
        data.textoBase,
        data.textos
    )

    tiempo_minilm = (
        perf_counter() - inicio_minilm
    ) * 1000

    # ========================================================
    # PREPARAR CANDIDATOS
    # ========================================================

    textos_candidatos = [
        candidato["titulo"]
        for candidato in candidatos
    ]

    # ========================================================
    # MPNET
    # ========================================================

    inicio_mpnet = perf_counter()

    resultados = procesar_similitudes(
        data.textoBase,
        textos_candidatos
    )

    tiempo_mpnet = (
        perf_counter() - inicio_mpnet
    ) * 1000

    # ========================================================
    # RECONSTRUIR ÍNDICES
    # ========================================================

    resultados_finales = []

    for resultado in resultados:

        indice_candidato = resultado["indice"]

        candidato = candidatos[
            indice_candidato
        ]

        resultados_finales.append({
            "indice": candidato["indice"],
            "titulo": candidato["titulo"],
            "similitud": resultado["similitud"]
        })

    # ========================================================
    # TIEMPO TOTAL
    # ========================================================

    tiempo_total = (
        perf_counter() - tiempo_total
    ) * 1000

    # ========================================================
    # ÚNICOS LOGS DE RENDIMIENTO
    # ========================================================

    print(
        f"[PERFORMANCE] "
        f"tesis={len(data.textos)} | "
        f"candidatos={len(candidatos)} | "
        f"MiniLM={tiempo_minilm:.2f}ms | "
        f"MPNet={tiempo_mpnet:.2f}ms | "
        f"TOTAL={tiempo_total:.2f}ms"
    )

    return resultados_finales
