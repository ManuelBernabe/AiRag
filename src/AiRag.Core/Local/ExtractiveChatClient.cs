using System.Runtime.CompilerServices;
using AiRag.Core.Rag;
using Microsoft.Extensions.AI;

namespace AiRag.Core.Local
{
    public sealed class ExtractiveChatClient : IChatClient
    {
        private const int MAX_EXTRACT_CHARS = 500;
        private const string FIRST_SOURCE_MARKER = "[1] ";

        public Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, BuildAnswer(messages))));
        }

        public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            foreach (var word in BuildAnswer(messages).Split(' '))
            {
                await Task.Yield();
                yield return new ChatResponseUpdate(ChatRole.Assistant, word + " ");
            }
        }

        public object? GetService(Type serviceType, object? serviceKey = null)
        {
            return serviceKey is null && serviceType.IsInstanceOfType(this) ? this : null;
        }

        public void Dispose()
        {
        }

        private static string BuildAnswer(IEnumerable<ChatMessage> messages)
        {
            var system = messages.FirstOrDefault(m => m.Role == ChatRole.System)?.Text ?? string.Empty;
            var sourcesStart = system.IndexOf(RagPrompt.SOURCES_HEADER, StringComparison.Ordinal);
            var firstSource = sourcesStart < 0 ? -1 : system.IndexOf(FIRST_SOURCE_MARKER, sourcesStart, StringComparison.Ordinal);
            if (firstSource < 0)
            {
                return "Modo local sin modelo: no hay fuentes indexadas para esta pregunta.";
            }
            var nextSource = system.IndexOf("\n[2] ", firstSource, StringComparison.Ordinal);
            var extract = (nextSource < 0 ? system[firstSource..] : system[firstSource..nextSource]).Trim();
            if (extract.Length > MAX_EXTRACT_CHARS)
            {
                extract = extract[..MAX_EXTRACT_CHARS] + "…";
            }
            return $"Modo local sin modelo. Fragmento más relevante: {extract}";
        }
    }
}
