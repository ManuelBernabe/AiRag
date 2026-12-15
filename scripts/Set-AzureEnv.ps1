param(
    [string]$ResourceGroup = "rg-airag",
    [string]$FoundryName = "aif-airag-7af5b0",
    [string]$SearchName = "srch-airag-7af5b0",
    [string]$AppInsightsName = "appi-airag",
    [switch]$WithTelemetry
)

$env:AiRag__Provider = "Azure"
$env:AiRag__Azure__OpenAIEndpoint = "https://$FoundryName.openai.azure.com/openai/v1/"
$env:AiRag__Azure__OpenAIApiKey = (az cognitiveservices account keys list -g $ResourceGroup -n $FoundryName --query key1 -o tsv)
$env:AiRag__Azure__ChatDeployment = "chat"
$env:AiRag__Azure__EmbeddingDeployment = "embeddings"
$env:AiRag__Azure__SearchEndpoint = "https://$SearchName.search.windows.net"
$env:AiRag__Azure__SearchApiKey = (az search admin-key show -g $ResourceGroup --service-name $SearchName --query primaryKey -o tsv)
if (-not $env:AiRag__Azure__OpenAIApiKey -or -not $env:AiRag__Azure__SearchApiKey) {
    throw "No se pudieron leer las claves. Comprueba 'az account show'."
}
if ($WithTelemetry) {
    $env:APPLICATIONINSIGHTS_CONNECTION_STRING = (az monitor app-insights component show -g $ResourceGroup -a $AppInsightsName --query connectionString -o tsv)
    $env:OTEL_TRACES_SAMPLER = "microsoft.fixed_percentage"
    $env:OTEL_TRACES_SAMPLER_ARG = "1.0"
}
"Modo Azure cargado en esta sesión de PowerShell."
