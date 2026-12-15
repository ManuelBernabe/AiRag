# AiRag

Proyecto de práctica en .NET 10 que reúne las piezas habituales de una solución de IA generativa: RAG, un agente con herramientas, un servidor MCP y una evaluación automática.

Funciona en dos modos:

- **Local** (por defecto): sin claves ni servicios externos. Usa un índice en memoria con búsqueda híbrida (vectorial + BM25, fusionadas con Reciprocal Rank Fusion), embeddings por hashing de palabras y un "modelo" que solo devuelve el fragmento más relevante. Sirve para desarrollar y para los tests.
- **Azure**: modelos desplegados en Microsoft Foundry (chat y embeddings) y Azure AI Search como índice vectorial con búsqueda híbrida.

## Proyectos

| Proyecto | Qué contiene |
|---|---|
| `src/AiRag.Core` | Troceado, almacén vectorial, servicio RAG, herramientas y componentes del modo local |
| `src/AiRag.Azure` | Azure AI Search, cliente de modelos y registro de servicios según el proveedor |
| `src/AiRag.Api` | Minimal API: `/documents`, `/search`, `/ask`, `/ask/stream` (Server-Sent Events), `/agent`, `/mcp`, `/health`, y una página de prueba en `/` |
| `src/AiRag.Mcp` | Herramientas MCP compartidas por la API y el servidor de consola |
| `src/AiRag.McpServer` | Servidor MCP por entrada/salida estándar con `search_docs` y `ask_docs` |
| `src/AiRag.Eval` | Evaluación sobre `dataset.json`: recuperación, groundedness y relevancia |
| `tests/AiRag.Tests` | Tests unitarios y de integración de la API (sin red) |
| `data/sample` | Documentos de ejemplo que se indexan al arrancar |

## Arrancar en local

```powershell
dotnet test
dotnet run --project src/AiRag.Eval
dotnet run --project src/AiRag.Api --launch-profile http
```

Con la API en marcha, `http://localhost:5221` abre una página para probar desde el navegador las preguntas, la búsqueda, el agente y la ingesta de documentos.

También se puede llamar directamente:

```powershell
Invoke-RestMethod "http://localhost:5221/search?q=búsqueda híbrida&top=2"
Invoke-RestMethod http://localhost:5221/ask -Method Post -ContentType "application/json; charset=utf-8" -Body '{"question":"¿Qué es HNSW?"}'
```

## Pasar a Azure

Hacen falta un recurso de Foundry con un modelo de chat y uno de embeddings desplegados, y un servicio de Azure AI Search. La configuración va por variables de entorno para no dejar claves en el repositorio:

```powershell
$env:AiRag__Provider = "Azure"
$env:AiRag__Azure__OpenAIEndpoint = "https://<recurso>.openai.azure.com/openai/v1/"
$env:AiRag__Azure__OpenAIApiKey = "<clave>"
$env:AiRag__Azure__ChatDeployment = "<despliegue de chat>"
$env:AiRag__Azure__EmbeddingDeployment = "<despliegue de embeddings>"
$env:AiRag__Azure__SearchEndpoint = "https://<servicio>.search.windows.net"
$env:AiRag__Azure__SearchApiKey = "<clave de administración>"
```

El índice `airag-docs` se crea solo en la primera ingesta. En este modo `/agent` queda operativo y la evaluación añade groundedness y relevancia (escala 1-5).

## Servidor MCP

`.mcp.json` ya lo registra para clientes que leen ese fichero desde la raíz del repositorio. Para probarlo a mano, el inspector oficial:

```powershell
npx @modelcontextprotocol/inspector dotnet run --no-launch-profile --project src/AiRag.McpServer
```

La API expone las mismas herramientas por HTTP en `/mcp`, para clientes remotos.

## Trazas

La API emite trazas de OpenTelemetry con la fuente `AiRag`: `rag.ingest`, `rag.search` y `rag.ask`, además de las llamadas al modelo y a embeddings con las convenciones de IA generativa. No exporta nada salvo que se defina una de estas variables:

- `OTEL_EXPORTER_OTLP_ENDPOINT`: envía por OTLP a cualquier colector (por ejemplo el panel de Aspire).
- `APPLICATIONINSIGHTS_CONNECTION_STRING`: envía a Application Insights.

## Docker

```powershell
docker build -t airag-api .
docker run --rm -p 8080:8080 airag-api
```

## Pendiente

- Probar la exportación de trazas contra un colector OTLP y preparar consultas KQL (Application Insights ya está probado).
- Autenticación con Entra ID en lugar de claves.
- Ingesta de PDF y Word, y troceado por tokens.
- Despliegue en Azure Container Apps desde GitHub Actions.
- Memoria de conversación y streaming en el agente.
