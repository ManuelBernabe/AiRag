using AiRag.Core.Rag;

namespace AiRag.Azure
{
    public sealed class AiRagOptions
    {
        public const string SECTION_NAME = "AiRag";
        public const string PROVIDER_LOCAL = "Local";
        public const string PROVIDER_AZURE = "Azure";

        public string Provider { get; set; } = PROVIDER_LOCAL;

        public string SeedFolder { get; set; } = "data/sample";

        public RagOptions Rag { get; set; } = new();

        public AzureOptions Azure { get; set; } = new();

        public bool UsesAzure => string.Equals(Provider, PROVIDER_AZURE, StringComparison.OrdinalIgnoreCase);
    }

    public sealed class AzureOptions
    {
        public string OpenAIEndpoint { get; set; } = string.Empty;

        public string OpenAIApiKey { get; set; } = string.Empty;

        public string ChatDeployment { get; set; } = string.Empty;

        public string EmbeddingDeployment { get; set; } = string.Empty;

        public string SearchEndpoint { get; set; } = string.Empty;

        public string SearchApiKey { get; set; } = string.Empty;

        public string SearchIndex { get; set; } = "airag-docs";
    }
}
