using AiRag.Core.Local;
using AiRag.Core.Rag;
using AiRag.Core.Storage;
using AiRag.Core.Tools;

namespace AiRag.Tests
{
    public class RagServiceTests
    {
        private const string CATS = "Los gatos domésticos duermen muchas horas al día y cazan ratones por instinto.";
        private const string ROCKETS = "Los cohetes orbitales queman combustible líquido para alcanzar la velocidad de escape.";

        private static RagService CreateService()
        {
            return new RagService(new InMemoryVectorStore(), new HashingEmbeddingGenerator(), new ExtractiveChatClient(), new RagOptions { Top = 2 });
        }

        [Fact]
        public async Task Ingest_ReturnsChunkCount()
        {
            var rag = CreateService();

            Assert.Equal(1, await rag.IngestAsync("cats", "Gatos", CATS));
            Assert.Equal(0, await rag.IngestAsync("empty", "Vacío", ""));
        }

        [Fact]
        public async Task Search_RanksMatchingDocumentFirst()
        {
            var rag = CreateService();
            await rag.IngestAsync("cats", "Gatos", CATS);
            await rag.IngestAsync("rockets", "Cohetes", ROCKETS);

            var citations = await rag.SearchAsync("¿Qué combustible queman los cohetes?");

            var citation = Assert.Single(citations);
            Assert.Equal("rockets", citation.DocumentId);
            Assert.Equal(1, citation.Number);
        }

        [Fact]
        public async Task Search_HonorsTop()
        {
            var rag = CreateService();
            await rag.IngestAsync("cats", "Gatos", CATS);
            await rag.IngestAsync("rockets", "Cohetes", ROCKETS);

            Assert.Single(await rag.SearchAsync("gatos", top: 1));
        }

        [Fact]
        public async Task Ingest_SameDocumentTwice_DoesNotDuplicate()
        {
            var rag = CreateService();
            await rag.IngestAsync("cats", "Gatos", CATS);
            await rag.IngestAsync("cats", "Gatos", CATS);

            Assert.Single(await rag.SearchAsync("gatos", top: 10));
        }

        [Fact]
        public async Task Ask_ReturnsAnswerGroundedOnTopCitation()
        {
            var rag = CreateService();
            await rag.IngestAsync("cats", "Gatos", CATS);
            await rag.IngestAsync("rockets", "Cohetes", ROCKETS);

            var answer = await rag.AskAsync("¿Cuánto duermen los gatos domésticos?");

            Assert.Equal("cats", answer.Citations[0].DocumentId);
            Assert.Contains("duermen muchas horas", answer.Answer);
        }

        [Fact]
        public async Task Ask_WithoutDocuments_SaysThereAreNoSources()
        {
            var answer = await CreateService().AskAsync("¿Hay algo?");

            Assert.Empty(answer.Citations);
            Assert.Contains("no hay fuentes", answer.Answer);
        }

        [Fact]
        public async Task Tools_SearchDocs_FormatsNumberedSources()
        {
            var rag = CreateService();
            await rag.IngestAsync("rockets", "Cohetes", ROCKETS);

            var text = await new RagTools(rag).SearchDocsAsync("cohetes");

            Assert.StartsWith("[1] Cohetes (rockets)", text);
        }

        [Fact]
        public void CosineSimilarity_IdenticalAndOrthogonalVectors()
        {
            Assert.Equal(1, VectorMath.CosineSimilarity([1f, 2f], [1f, 2f]), 5);
            Assert.Equal(0, VectorMath.CosineSimilarity([1f, 0f], [0f, 1f]), 5);
            Assert.Equal(0, VectorMath.CosineSimilarity([0f, 0f], [1f, 1f]), 5);
        }
    }
}
