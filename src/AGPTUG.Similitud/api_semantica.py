from sentence_transformers import SentenceTransformer, util
import unicodedata


# ============================================================
# MODELO SEMÁNTICO PRECISO
# ============================================================

model = SentenceTransformer(
    "all-mpnet-base-v2"
)


# ============================================================
# LIMPIEZA
# ============================================================

def limpiar(texto: str) -> str:

    texto = texto.lower()

    texto = ''.join(
        c
        for c in unicodedata.normalize('NFD', texto)
        if unicodedata.category(c) != 'Mn'
    )

    return texto.strip()


# ============================================================
# PROCESAMIENTO MPNet
# ============================================================

def procesar_similitudes(
    texto_base: str,
    textos: list[str]
) -> list[dict]:

    if not textos:
        return []

    texto_base_limpio = limpiar(
        texto_base
    )

    textos_limpios = [
        limpiar(texto)
        for texto in textos
    ]

    # ========================================================
    # EMBEDDINGS
    # ========================================================

    embeddings = model.encode(
        [texto_base_limpio] + textos_limpios,
        convert_to_tensor=True,
        normalize_embeddings=True,
        batch_size=32
    )

    embedding_base = embeddings[0]

    embeddings_candidatos = embeddings[1:]

    # ========================================================
    # SIMILITUD
    # ========================================================

    similitudes = util.cos_sim(
        embedding_base,
        embeddings_candidatos
    )[0]

    # ========================================================
    # RESULTADOS
    # ========================================================

    resultados = [
        {
            "indice": indice,
            "titulo": textos[indice],
            "similitud": round(
                similitud.item() * 100,
                2
            )
        }
        for indice, similitud in enumerate(similitudes)
    ]

    # ========================================================
    # ORDENAR
    # ========================================================

    resultados.sort(
        key=lambda x: x["similitud"],
        reverse=True
    )

    return resultados