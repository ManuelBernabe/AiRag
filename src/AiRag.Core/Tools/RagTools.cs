using System.ComponentModel;
using System.Text;
using AiRag.Core.Rag;

namespace AiRag.Core.Tools
{
    public sealed class RagTools
    {
        private readonly RagService _rag;

        public RagTools(RagService rag)
        {
            _rag = rag;
        }

        [Description("Busca en la documentación indexada y devuelve los fragmentos más relevantes con su documento de origen.")]
        public async Task<string> SearchDocsAsync(
            [Description("Texto o pregunta a buscar")] string query,
            [Description("Número máximo de fragmentos")] int top = 3,
            CancellationToken cancellationToken = default)
        {
            var citations = await _rag.SearchAsync(query, top, cancellationToken);
            if (citations.Count == 0)
            {
                return "Sin resultados.";
            }
            var builder = new StringBuilder();
            foreach (var citation in citations)
            {
                builder.AppendLine($"[{citation.Number}] {citation.Title} ({citation.DocumentId})").AppendLine(citation.Content).AppendLine();
            }
            return builder.ToString();
        }

        [Description("Responde una pregunta usando solo la documentación indexada y cita las fuentes utilizadas.")]
        public async Task<string> AskDocsAsync(
            [Description("Pregunta en lenguaje natural")] string question,
            CancellationToken cancellationToken = default)
        {
            var answer = await _rag.AskAsync(question, cancellationToken);
            var sources = string.Join("; ", answer.Citations.Select(c => $"[{c.Number}] {c.Title}"));
            return $"{answer.Answer}\n\nFuentes: {sources}";
        }
    }
}
