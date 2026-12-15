using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace AiRag.Tests
{
    public class ApiTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public ApiTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Health_ReturnsOk()
        {
            var response = await _client.GetAsync("/health");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task Root_ServesTheTestPage()
        {
            var response = await _client.GetAsync("/");
            var body = await response.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
            Assert.Contains("/ask/stream", body);
        }

        [Fact]
        public async Task Search_ReturnsSeededDocumentFirst()
        {
            var citations = await _client.GetFromJsonAsync<JsonElement>("/search?q=" + Uri.EscapeDataString("algoritmo HNSW vecinos aproximados") + "&top=2");

            Assert.Equal("busqueda-vectorial", citations[0].GetProperty("documentId").GetString());
            Assert.True(citations.GetArrayLength() <= 2);
        }

        [Fact]
        public async Task Search_WithoutQuery_ReturnsBadRequest()
        {
            var response = await _client.GetAsync("/search?q=%20");

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task Ask_ReturnsAnswerWithCitations()
        {
            var response = await _client.PostAsJsonAsync("/ask", new { question = "¿Qué diferencia hay entre MCP y A2A?" });
            var body = await response.Content.ReadFromJsonAsync<JsonElement>();

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.False(string.IsNullOrWhiteSpace(body.GetProperty("answer").GetString()));
            Assert.Equal("agentes-y-mcp", body.GetProperty("citations")[0].GetProperty("documentId").GetString());
        }

        [Fact]
        public async Task Ask_EmptyQuestion_ReturnsBadRequest()
        {
            var response = await _client.PostAsJsonAsync("/ask", new { question = "" });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task AskStream_EmitsCitationsThenDeltasThenDone()
        {
            var response = await _client.PostAsJsonAsync("/ask/stream", new { question = "¿Qué es el grounding?" });
            var body = await response.Content.ReadAsStringAsync();
            var events = body.Split('\n').Where(l => l.StartsWith("event: ", StringComparison.Ordinal)).Select(l => l[7..].Trim()).ToList();

            Assert.Equal("text/event-stream", response.Content.Headers.ContentType?.MediaType);
            Assert.Equal("citations", events[0]);
            Assert.Equal("done", events[^1]);
            Assert.Contains("delta", events);
            Assert.All(events.Skip(1).SkipLast(1), e => Assert.Equal("delta", e));
        }

        [Fact]
        public async Task Documents_IngestedDocumentBecomesSearchable()
        {
            var ingest = await _client.PostAsJsonAsync("/documents", new { id = "kql", title = "KQL", text = "Kusto es el lenguaje de consultas de Application Insights." });
            var citations = await _client.GetFromJsonAsync<JsonElement>("/search?q=Kusto&top=1");

            Assert.Equal(HttpStatusCode.OK, ingest.StatusCode);
            Assert.Equal("kql", citations[0].GetProperty("documentId").GetString());
        }

        [Fact]
        public async Task Documents_MissingText_ReturnsBadRequest()
        {
            var response = await _client.PostAsJsonAsync("/documents", new { id = "x", title = "X", text = "" });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task Agent_InLocalMode_ReturnsNotImplemented()
        {
            var response = await _client.PostAsJsonAsync("/agent", new { message = "hola" });

            Assert.Equal(HttpStatusCode.NotImplemented, response.StatusCode);
        }

        [Fact]
        public async Task Mcp_Initialize_AdvertisesToolsCapability()
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, "/mcp")
            {
                Content = JsonContent.Create(new { jsonrpc = "2.0", id = 1, method = "initialize", @params = new { protocolVersion = "2025-06-18", capabilities = new { }, clientInfo = new { name = "tests", version = "1.0" } } })
            };
            request.Headers.Accept.ParseAdd("application/json");
            request.Headers.Accept.ParseAdd("text/event-stream");

            var response = await _client.SendAsync(request);
            var body = await response.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("airag-docs", body);
            Assert.Contains("\"tools\"", body);
        }
    }
}
