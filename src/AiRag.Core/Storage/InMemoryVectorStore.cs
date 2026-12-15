using System.Collections.Concurrent;

namespace AiRag.Core.Storage
{
    public sealed class InMemoryVectorStore : IVectorStore
    {
        private readonly ConcurrentDictionary<string, EmbeddedChunk> _chunks = new();

        public Task EnsureCreatedAsync(int dimensions, CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public Task UpsertAsync(IReadOnlyList<EmbeddedChunk> chunks, CancellationToken cancellationToken = default)
        {
            foreach (var chunk in chunks)
            {
                _chunks[chunk.Chunk.Id] = chunk;
            }
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<ScoredChunk>> SearchAsync(string queryText, ReadOnlyMemory<float> queryVector, int top, CancellationToken cancellationToken = default)
        {
            var snapshot = _chunks.Values.ToDictionary(c => c.Chunk.Id);
            var vectorRanking = RankByVector(snapshot.Values, queryVector);
            var keywordRanking = RankByKeywords(snapshot, queryText);
            IReadOnlyList<ScoredChunk> results = ReciprocalRankFusion.Fuse(vectorRanking, keywordRanking)
                .Take(top)
                .Select(r => new ScoredChunk(snapshot[r.Key].Chunk, r.Value))
                .ToList();
            return Task.FromResult(results);
        }

        private static List<string> RankByVector(IEnumerable<EmbeddedChunk> chunks, ReadOnlyMemory<float> queryVector)
        {
            return chunks
                .Select(c => (c.Chunk.Id, Score: VectorMath.CosineSimilarity(c.Vector.Span, queryVector.Span)))
                .Where(c => c.Score > 0)
                .OrderByDescending(c => c.Score)
                .Select(c => c.Id)
                .ToList();
        }

        private static List<string> RankByKeywords(Dictionary<string, EmbeddedChunk> chunks, string queryText)
        {
            var texts = chunks.ToDictionary(c => c.Key, c => $"{c.Value.Chunk.Title} {c.Value.Chunk.Content}");
            return Bm25Scorer.Score(queryText, texts)
                .OrderByDescending(s => s.Value)
                .Select(s => s.Key)
                .ToList();
        }
    }
}
