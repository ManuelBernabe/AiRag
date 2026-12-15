namespace AiRag.Core.Rag
{
    public sealed record Citation(int Number, string DocumentId, string Title, string ChunkId, double Score, string Content);

    public sealed record RagAnswer(string Answer, IReadOnlyList<Citation> Citations);

    public sealed record RagStreamingAnswer(IReadOnlyList<Citation> Citations, IAsyncEnumerable<string> Deltas);
}
