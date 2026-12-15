using System.ComponentModel;
using AiRag.Core.Tools;
using ModelContextProtocol.Server;

namespace AiRag.Mcp
{
    [McpServerToolType]
    public sealed class DocsMcpTools
    {
        private readonly RagTools _tools;

        public DocsMcpTools(RagTools tools)
        {
            _tools = tools;
        }

        [McpServerTool(Name = "search_docs")]
        [Description("Busca en la documentación indexada y devuelve los fragmentos más relevantes con su documento de origen.")]
        public Task<string> SearchDocsAsync(
            [Description("Texto o pregunta a buscar")] string query,
            [Description("Número máximo de fragmentos")] int top = 3,
            CancellationToken cancellationToken = default)
        {
            return _tools.SearchDocsAsync(query, top, cancellationToken);
        }

        [McpServerTool(Name = "ask_docs")]
        [Description("Responde una pregunta usando solo la documentación indexada y cita las fuentes utilizadas.")]
        public Task<string> AskDocsAsync(
            [Description("Pregunta en lenguaje natural")] string question,
            CancellationToken cancellationToken = default)
        {
            return _tools.AskDocsAsync(question, cancellationToken);
        }
    }
}
