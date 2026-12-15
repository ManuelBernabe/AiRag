# AiRag

Proyecto personal de práctica en .NET 10 para preparar un puesto de Senior AI Engineer (.NET + Azure AI): RAG, agentes, MCP, evaluación, Foundry y Azure AI Search. La estructura y los comandos están en `README.md`.

## Estilo de código

- Namespaces con llaves, nunca file-scoped.
- Usings sin líneas en blanco entre ellos; una sola línea en blanco antes del namespace.
- Constantes en UPPER_SNAKE_CASE.
- Sin comentarios en el código.
- Gestión central de paquetes en `Directory.Packages.props`.

## Forma de trabajar

- No hacer commits ni push sin que se pida de forma explícita. Mensajes de commit en inglés, sin líneas de atribución.
- Las claves van solo en variables de entorno `AiRag__Azure__...`, nunca en ficheros. `scripts/Set-AzureEnv.ps1` las lee de `az` y las deja en la sesión.
- Antes de dar algo por terminado, verificarlo en ejecución: `dotnet test`, `dotnet run --project src/AiRag.Eval` y la API en vivo. Compilar no es verificar.
- Los recursos de Azure viven en la suscripción personal, grupo `rg-airag`. Comprobar `az account show` antes de crear o borrar nada.

## Recursos de Azure (`rg-airag`, swedencentral)

- Azure AI Search gratuito: `srch-airag-7af5b0`, índice `airag-docs`.
- Foundry: `aif-airag-7af5b0`, despliegues `chat` (gpt-5.4-mini, DataZoneStandard) y `embeddings` (text-embedding-3-small).
- Application Insights `appi-airag` sobre el espacio `log-airag`.

## Estado

Verificado: modo Local, modo Azure (evaluación y todos los endpoints), imagen Docker en ambos modos, CI de GitHub Actions y exportación de trazas a Application Insights.

Muestreo de trazas: el exportador de Azure Monitor descarta por defecto trazas completas cuando llegan en ráfaga. Por eso faltaba en Application Insights el primer `rag.ingest` del arranque (llegaban 2 de 3) y parte de las llamadas seguidas a `/mcp` (3 de 5); no era retraso de ingesta ni pérdida al matar el proceso. `Set-AzureEnv.ps1 -WithTelemetry` fija `OTEL_TRACES_SAMPLER=microsoft.fixed_percentage` y `OTEL_TRACES_SAMPLER_ARG=1.0`, y con eso llegan todas. Fuera del script, por ejemplo en un contenedor, hay que pasar esas dos variables a mano.

Pendiente: ver la sección "Pendiente" de `README.md`.
