from sentence_transformers import SentenceTransformer, util
import torch


class SimilarityEngine:

    def __init__(
        self,
        model_name: str = "all-MiniLM-L6-v2",
        batch_size: int = 32,
        threshold: float = 0.60
    ):
        self.model = SentenceTransformer(model_name)
        self.batch_size = batch_size
        self.threshold = threshold

        # ========================================================
        # CACHE DE EMBEDDINGS
        # ========================================================

        self.embedding_cache = {}

    def _obtener_embeddings(
        self,
        textos: list[str]
    ):

        embeddings = [None] * len(textos)

        textos_nuevos = []
        indices_nuevos = []

        # ========================================================
        # BUSCAR EMBEDDINGS EXISTENTES
        # ========================================================

        for index, texto in enumerate(textos):

            if texto in self.embedding_cache:

                embeddings[index] = self.embedding_cache[texto]

            else:

                textos_nuevos.append(texto)
                indices_nuevos.append(index)

        # ========================================================
        # GENERAR SOLO EMBEDDINGS NUEVOS
        # ========================================================

        if textos_nuevos:

            nuevos_embeddings = self.model.encode(
                textos_nuevos,
                convert_to_tensor=True,
                normalize_embeddings=True,
                batch_size=self.batch_size
            )

            for index, embedding in zip(
                indices_nuevos,
                nuevos_embeddings
            ):

                embedding = embedding.cpu()

                self.embedding_cache[
                    textos[index]
                ] = embedding

                embeddings[index] = embedding

        return embeddings

    def compare(
        self,
        target_title: str,
        candidate_titles: list[str]
    ) -> list[dict]:

        if not candidate_titles:
            return []

        # ========================================================
        # EMBEDDING DE LA NUEVA TESIS
        # ========================================================

        target_embedding = self.model.encode(
            target_title,
            convert_to_tensor=True,
            normalize_embeddings=True
        )

        # ========================================================
        # EMBEDDINGS DE TESIS EXISTENTES
        # ========================================================

        candidate_embeddings = self._obtener_embeddings(
            candidate_titles
        )

        candidate_embeddings = torch.stack(
            candidate_embeddings
        ).to(target_embedding.device)

        # ========================================================
        # SIMILITUD VECTORIAL
        # ========================================================

        similarities = util.cos_sim(
            target_embedding,
            candidate_embeddings
        )[0]

        # ========================================================
        # FILTRAR
        # ========================================================

        results = []

        for index, similarity in enumerate(similarities):

            score = similarity.item()

            if score >= self.threshold:

                results.append({
                    "indice": index,
                    "titulo": candidate_titles[index],
                    "similitud": round(score * 100, 2)
                })

        # ========================================================
        # ORDENAR
        # ========================================================

        results.sort(
            key=lambda x: x["similitud"],
            reverse=True
        )

        return results