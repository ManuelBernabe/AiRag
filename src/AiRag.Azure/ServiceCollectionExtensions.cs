using System.ClientModel;
using AiRag.Core.Local;
using AiRag.Core.Rag;
using AiRag.Core.Storage;
using AiRag.Core.Tools;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenAI;

namespace AiRag.Azure
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddAiRag(this IServiceCollection services, IConfiguration configuration)
        {
            var options = configuration.GetSection(AiRagOptions.SECTION_NAME).Get<AiRagOptions>() ?? new AiRagOptions();
            services.AddSingleton(options);
            services.AddSingleton(options.Rag);
            if (options.UsesAzure)
            {
                AddAzureServices(services, options.Azure);
            }
            else
            {
                services.AddSingleton<IVectorStore, InMemoryVectorStore>();
                AddModels(services, new ExtractiveChatClient(), new HashingEmbeddingGenerator());
            }
            services.AddSingleton<RagService>();
            services.AddSingleton<RagTools>();
            services.AddSingleton<DocumentSeeder>();
            return services;
        }

        private static void AddAzureServices(IServiceCollection services, AzureOptions azure)
        {
            Require(azure.OpenAIEndpoint, nameof(azure.OpenAIEndpoint));
            Require(azure.OpenAIApiKey, nameof(azure.OpenAIApiKey));
            Require(azure.ChatDeployment, nameof(azure.ChatDeployment));
            Require(azure.EmbeddingDeployment, nameof(azure.EmbeddingDeployment));
            Require(azure.SearchEndpoint, nameof(azure.SearchEndpoint));
            Require(azure.SearchApiKey, nameof(azure.SearchApiKey));
            var client = new OpenAIClient(
                new ApiKeyCredential(azure.OpenAIApiKey),
                new OpenAIClientOptions { Endpoint = new Uri(azure.OpenAIEndpoint) });
            AddModels(services, client.GetChatClient(azure.ChatDeployment).AsIChatClient(), client.GetEmbeddingClient(azure.EmbeddingDeployment).AsIEmbeddingGenerator());
            services.AddSingleton<IVectorStore>(new AzureSearchVectorStore(azure));
        }

        private static void AddModels(IServiceCollection services, IChatClient chat, IEmbeddingGenerator<string, Embedding<float>> embeddings)
        {
            services.AddSingleton(new ChatClientBuilder(chat).UseOpenTelemetry(sourceName: RagTelemetry.SOURCE_NAME).Build());
            services.AddSingleton(new EmbeddingGeneratorBuilder<string, Embedding<float>>(embeddings).UseOpenTelemetry(sourceName: RagTelemetry.SOURCE_NAME).Build());
        }

        private static void Require(string value, string name)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidOperationException($"Falta la configuración {AiRagOptions.SECTION_NAME}:Azure:{name} (variable de entorno {AiRagOptions.SECTION_NAME}__Azure__{name}).");
            }
        }
    }
}
