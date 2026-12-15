namespace AiRag.Core.Chunking
{
    public sealed record DocumentChunk(string Id, string DocumentId, string Title, int Index, string Content);
}
