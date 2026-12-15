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

Pendiente: ver la sección "Pendiente" de `README.md`. Queda una duda abierta: en una ejecución faltó en Application Insights el primer `rag.ingest` del arranque; no se sabe si fue retraso de ingesta o pérdida al matar el proceso sin vaciado final.
