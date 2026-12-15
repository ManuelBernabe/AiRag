using AiRag.Core.Chunking;

namespace AiRag.Tests
{
    public class TextChunkerTests
    {
        [Fact]
        public void Split_EmptyText_ReturnsNoChunks()
        {
            var chunks = new TextChunker().Split("doc", "Doc", "   ");

            Assert.Empty(chunks);
        }

        [Fact]
        public void Split_ShortText_ReturnsSingleChunk()
        {
            var chunks = new TextChunker(100, 10).Split("doc", "Doc", "Hola mundo");

            var chunk = Assert.Single(chunks);
            Assert.Equal("doc-0000", chunk.Id);
            Assert.Equal("Hola mundo", chunk.Content);
        }

        [Fact]
        public void Split_LongText_RespectsMaxSizeAndKeepsOrder()
        {
            var text = string.Join("\n\n", Enumerable.Range(0, 30).Select(i => $"Párrafo número {i} con algo de contenido."));

            var chunks = new TextChunker(200, 40).Split("doc", "Doc", text);

            Assert.True(chunks.Count > 1);
            Assert.All(chunks, c => Assert.True(c.Content.Length <= 200));
            Assert.Equal(Enumerable.Range(0, chunks.Count), chunks.Select(c => c.Index));
            Assert.Contains("Párrafo número 0", chunks[0].Content);
            Assert.Contains("Párrafo número 29", chunks[^1].Content);
        }

        [Fact]
        public void Split_ConsecutiveChunks_ShareOverlap()
        {
            var text = string.Join("\n\n", Enumerable.Range(0, 20).Select(i => $"Frase {i:D2} de relleno para forzar cortes."));

            var chunks = new TextChunker(150, 30).Split("doc", "Doc", text);

            Assert.Contains(chunks[0].Content[^20..], chunks[1].Content);
        }

        [Fact]
        public void Split_ParagraphLongerThanMax_IsSplit()
        {
            var chunks = new TextChunker(100, 20).Split("doc", "Doc", new string('a', 450));

            Assert.True(chunks.Count >= 5);
            Assert.All(chunks, c => Assert.True(c.Content.Length <= 100));
        }

        [Theory]
        [InlineData(0, 0)]
        [InlineData(100, 100)]
        [InlineData(100, -1)]
        public void Constructor_InvalidSizes_Throws(int maxChars, int overlap)
        {
            Assert.ThrowsAny<ArgumentOutOfRangeException>(() => new TextChunker(maxChars, overlap));
        }
    }
}
