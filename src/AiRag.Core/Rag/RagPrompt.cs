using System.Text;

namespace AiRag.Core.Rag
{
    public static class RagPrompt
    {
        public const string SOURCES_HEADER = "FUENTES:";
        private const string INSTRUCTIONS = """
            Eres un asistente que responde únicamente con la información de las fuentes numeradas.
            Cita cada afirmación con el número de su fuente entre corchetes, por ejemplo [1].
            Si las fuentes no contienen la respuesta, di que no lo sabes. No inventes datos.
            """;

        public static string BuildSystemMessage(IReadOnlyList<Citation> citations)
        {
            var builder = new StringBuilder(INSTRUCTIONS).AppendLine().AppendLine().AppendLine(SOURCES_HEADER);
            foreach (var citation in citations)
            {
                builder.AppendLine($"[{citation.Number}] {citation.Title}").AppendLine(citation.Content).AppendLine();
            }
            return builder.ToString();
        }
    }
}
