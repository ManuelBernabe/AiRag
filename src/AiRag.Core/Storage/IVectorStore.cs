using AiRag.Core.Chunking;

namespace AiRag.Core.Storage
{
    public sealed record EmbeddedChunk(DocumentChunk Chunk, ReadOnlyMemory<float> Vector);

    public sealed record ScoredChunk(DocumentChunk Chunk, double Score);

    public interface IVectorStore
    {
        Task EnsureCreatedAsync(int dimensions, CancellationToken cancellationToken = default);

        Task UpsertAsync(IReadOnlyList<EmbeddedChunk> chunks, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<ScoredChunk>> SearchAsync(string queryText, ReadOnlyMemory<float> queryVector, int top, CancellationToken cancellationToken = default);
    }
}
