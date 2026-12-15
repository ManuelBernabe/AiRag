using System.Diagnostics;

namespace AiRag.Core.Rag
{
    public static class RagTelemetry
    {
        public const string SOURCE_NAME = "AiRag";
        public const string ACTIVITY_INGEST = "rag.ingest";
        public const string ACTIVITY_SEARCH = "rag.search";
        public const string ACTIVITY_ASK = "rag.ask";
        public const string TAG_DOCUMENT_ID = "rag.document.id";
        public const string TAG_CHUNKS = "rag.chunks";
        public const string TAG_TOP = "rag.top";
        public const string TAG_RESULTS = "rag.results";
        public const string TAG_TOP_SCORE = "rag.top_score";

        public static readonly ActivitySource Source = new(SOURCE_NAME);
    }
}
