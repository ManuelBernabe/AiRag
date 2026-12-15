# Búsqueda vectorial e híbrida

La búsqueda vectorial compara el significado de los textos, no sus palabras exactas. Cada texto se representa como un vector y la similitud se mide normalmente con la similitud del coseno.

La búsqueda por palabras clave, como BM25, funciona muy bien con términos exactos: códigos de error, nombres propios o identificadores. La búsqueda vectorial funciona mejor con sinónimos y preguntas formuladas de otra manera.

La búsqueda híbrida ejecuta ambas a la vez y fusiona los resultados con Reciprocal Rank Fusion. Azure AI Search la aplica cuando una misma consulta incluye texto y una consulta vectorial.

HNSW es el algoritmo de vecinos aproximados más habitual en los índices vectoriales. Sacrifica algo de exactitud a cambio de consultas mucho más rápidas que una comparación exhaustiva.
