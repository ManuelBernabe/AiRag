# Qué es RAG

RAG (Retrieval-Augmented Generation) combina un buscador con un modelo generativo. En lugar de confiar en la memoria del modelo, primero se recuperan fragmentos de documentos relevantes y después se le pide al modelo que responda usando solo esos fragmentos.

El flujo tiene dos fases. En la ingesta, cada documento se trocea en fragmentos, cada fragmento se convierte en un vector mediante un modelo de embeddings y se guarda en un índice vectorial. En la consulta, la pregunta se convierte en un vector, se buscan los fragmentos más cercanos y se construye el prompt con ellos.

El tamaño del fragmento es una decisión importante. Fragmentos muy grandes mezclan temas y diluyen la relevancia; fragmentos muy pequeños pierden contexto. Un solapamiento entre fragmentos consecutivos evita cortar una idea por la mitad.

El grounding consiste en que cada afirmación de la respuesta esté respaldada por una fuente recuperada. Pedir al modelo que cite el número de la fuente permite comprobarlo y reduce las alucinaciones.
