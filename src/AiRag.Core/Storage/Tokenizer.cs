using System.Collections.Frozen;
using System.Text.RegularExpressions;

namespace AiRag.Core.Storage
{
    public static partial class Tokenizer
    {
        private static readonly FrozenSet<string> STOP_WORDS = new[]
        {
            "algo", "ante", "cada", "como", "cómo", "con", "cual", "cuál", "cuando", "cuándo", "del", "desde", "donde", "dónde",
            "ella", "ellas", "ellos", "entre", "era", "eres", "esa", "esas", "ese", "eso", "esos", "esta", "está", "están",
            "estas", "este", "esto", "estos", "fue", "han", "hay", "las", "los", "más", "muy", "nos", "para", "pero", "por",
            "porque", "que", "qué", "quien", "quién", "sea", "ser", "sin", "sirve", "sobre", "son", "sus", "también", "tiene",
            "tienen", "una", "unas", "uno", "unos", "the", "and", "for", "with", "that", "this", "are", "was", "what", "how"
        }.ToFrozenSet(StringComparer.Ordinal);

        public static IEnumerable<string> Tokenize(string text)
        {
            return WordRegex().Matches(text.ToLowerInvariant()).Select(m => m.Value).Where(w => !STOP_WORDS.Contains(w));
        }

        [GeneratedRegex(@"[\p{L}\p{N}]{3,}")]
        private static partial Regex WordRegex();
    }
}
