namespace AiRag.Core.Rag
{
    public sealed class RagOptions
    {
        public int Top { get; set; } = 4;

        public int ChunkSize { get; set; } = 1000;

        public int ChunkOverlap { get; set; } = 150;
    }
}
