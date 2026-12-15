using System.Runtime.CompilerServices;
using AiRag.Core.Chunking;
using AiRag.Core.Storage;
using Microsoft.Extensions.AI;

namespace AiRag.Core.Rag
{
    public sealed class RagService
    {
        private readonly IVectorStore _store;
        private readonly IEmbeddingGenerator<string, Embedding<float>> _embeddings;
        private readonly IChatClient _chat;
        private readonly RagOptions _options;
        private readonly TextChunker _chunker;

        public RagService(IVectorStore store, IEmbeddingGenerator<string, Embedding<float>> embeddings, IChatClient chat, RagOptions options)
        {
            _store = store;
            _embeddings = embeddings;
            _chat = chat;
            _options = options;
            _chunker = new TextChunker(options.ChunkSize, options.ChunkOverlap);
        }

        public async Task<int> IngestAsync(string documentId, string title, string text, CancellationToken cancellationToken = default)
        {
            using var activity = RagTelemetry.Source.StartActivity(RagTelemetry.ACTIVITY_INGEST);
            activity?.SetTag(RagTelemetry.TAG_DOCUMENT_ID, documentId);
            var chunks = _chunker.Split(documentId, title, text);
            activity?.SetTag(RagTelemetry.TAG_CHUNKS, chunks.Count);
            if (chunks.Count == 0)
            {
                return 0;
            }
            var vectors = await _embeddings.GenerateAsync(chunks.Select(c => c.Content), cancellationToken: cancellationToken);
            await _store.EnsureCreatedAsync(vectors[0].Vector.Length, cancellationToken);
            var embedded = chunks.Select((chunk, i) => new EmbeddedChunk(chunk, vectors[i].Vector)).ToList();
            await _store.UpsertAsync(embedded, cancellationToken);
            return chunks.Count;
        }

        public async Task<IReadOnlyList<Citation>> SearchAsync(string query, int? top = null, CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(query);
            using var activity = RagTelemetry.Source.StartActivity(RagTelemetry.ACTIVITY_SEARCH);
            var size = top ?? _options.Top;
            var vectors = await _embeddings.GenerateAsync([query], cancellationToken: cancellationToken);
            var results = await _store.SearchAsync(query, vectors[0].Vector, size, cancellationToken);
            activity?.SetTag(RagTelemetry.TAG_TOP, size);
            activity?.SetTag(RagTelemetry.TAG_RESULTS, results.Count);
            activity?.SetTag(RagTelemetry.TAG_TOP_SCORE, results.Count == 0 ? 0 : results[0].Score);
            return results
                .Select((r, i) => new Citation(i + 1, r.Chunk.DocumentId, r.Chunk.Title, r.Chunk.Id, r.Score, r.Chunk.Content))
                .ToList();
        }

        public async Task<RagAnswer> AskAsync(string question, CancellationToken cancellationToken = default)
        {
            using var activity = RagTelemetry.Source.StartActivity(RagTelemetry.ACTIVITY_ASK);
            var citations = await SearchAsync(question, cancellationToken: cancellationToken);
            var response = await _chat.GetResponseAsync(BuildMessages(question, citations), cancellationToken: cancellationToken);
            return new RagAnswer(response.Text, citations);
        }

        public async Task<RagStreamingAnswer> AskStreamingAsync(string question, CancellationToken cancellationToken = default)
        {
            var citations = await SearchAsync(question, cancellationToken: cancellationToken);
            return new RagStreamingAnswer(citations, StreamAsync(BuildMessages(question, citations), cancellationToken));
        }

        private async IAsyncEnumerable<string> StreamAsync(List<ChatMessage> messages, [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            using var activity = RagTelemetry.Source.StartActivity(RagTelemetry.ACTIVITY_ASK);
            await foreach (var update in _chat.GetStreamingResponseAsync(messages, cancellationToken: cancellationToken))
            {
                if (!string.IsNullOrEmpty(update.Text))
                {
                    yield return update.Text;
                }
            }
        }

        private static List<ChatMessage> BuildMessages(string question, IReadOnlyList<Citation> citations)
        {
            return
            [
                new(ChatRole.System, RagPrompt.BuildSystemMessage(citations)),
                new(ChatRole.User, question)
            ];
        }
    }
}
