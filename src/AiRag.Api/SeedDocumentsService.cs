using AiRag.Azure;
using AiRag.Core.Rag;

namespace AiRag.Api
{
    public sealed class SeedDocumentsService : IHostedService
    {
        private readonly DocumentSeeder _seeder;
        private readonly AiRagOptions _options;
        private readonly ILogger<SeedDocumentsService> _logger;

        public SeedDocumentsService(DocumentSeeder seeder, AiRagOptions options, ILogger<SeedDocumentsService> logger)
        {
            _seeder = seeder;
            _options = options;
            _logger = logger;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            var chunks = await _seeder.SeedAsync(_options.SeedFolder, cancellationToken);
            _logger.LogInformation("Indexed {Chunks} chunks from {Folder} using provider {Provider}", chunks, _options.SeedFolder, _options.Provider);
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
