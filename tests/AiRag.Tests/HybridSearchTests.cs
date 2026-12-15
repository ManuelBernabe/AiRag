using AiRag.Core.Chunking;
using AiRag.Core.Local;
using AiRag.Core.Storage;
using Microsoft.Extensions.AI;

namespace AiRag.Tests
{
    public class HybridSearchTests
    {
        [Fact]
        public void Bm25_RareTermOutweighsCommonTerm()
        {
            var documents = new Dictionary<string, string>
            {
                ["a"] = "error error error genérico del sistema",
                ["b"] = "error de conexión con código HUBE4041",
                ["c"] = "error al guardar el presupuesto"
            };

            var scores = Bm25Scorer.Score("error HUBE4041", documents);

            Assert.Equal("b", scores.MaxBy(s => s.Value).Key);
            Assert.Equal(3, scores.Count);
        }

        [Fact]
        public void Bm25_UnknownTerms_ReturnNoScores()
        {
            var scores = Bm25Scorer.Score("inexistente", new Dictionary<string, string> { ["a"] = "texto cualquiera" });

            Assert.Empty(scores);
        }

        [Fact]
        public void Tokenizer_DropsStopWordsAndShortTokens()
        {
            var tokens = Tokenizer.Tokenize("¿Para qué sirve el solapamiento entre los fragmentos?");

            Assert.Equal(["solapamiento", "fragmentos"], tokens);
        }

        [Fact]
        public void Rrf_ItemInBothRankings_BeatsItemLeadingOnlyOne()
        {
            var fused = ReciprocalRankFusion.Fuse(["x", "y", "z"], ["w", "y"]);

            Assert.Equal("y", fused[0].Key);
            Assert.Equal(1.0 / 62 + 1.0 / 62, fused[0].Value, 10);
            Assert.Equal(4, fused.Count);
        }

        [Fact]
        public void Rrf_EmptyRankings_ReturnNothing()
        {
            Assert.Empty(ReciprocalRankFusion.Fuse([], []));
        }

        [Fact]
        public async Task Store_KeywordOnlyMatch_IsStillRetrieved()
        {
            var store = new InMemoryVectorStore();
            var orthogonal = new float[] { 0f, 1f };
            await store.UpsertAsync(
            [
                new EmbeddedChunk(new DocumentChunk("a-0000", "a", "Códigos", 0, "El código HUBE4041 indica obra bloqueada."), orthogonal),
                new EmbeddedChunk(new DocumentChunk("b-0000", "b", "Otros", 0, "Texto sin relación."), orthogonal)
            ]);

            var results = await store.SearchAsync("HUBE4041", new float[] { 1f, 0f }, 5);

            var result = Assert.Single(results);
            Assert.Equal("a", result.Chunk.DocumentId);
        }

        [Fact]
        public async Task Store_NoMatchInEitherRanking_ReturnsEmpty()
        {
            var store = new InMemoryVectorStore();
            var embeddings = await new HashingEmbeddingGenerator().GenerateAsync(["gatos domésticos", "zzzz"]);
            await store.UpsertAsync([new EmbeddedChunk(new DocumentChunk("a-0000", "a", "Gatos", 0, "gatos domésticos"), embeddings[0].Vector)]);

            Assert.Empty(await store.SearchAsync("zzzz", embeddings[1].Vector, 5));
        }
    }
}
