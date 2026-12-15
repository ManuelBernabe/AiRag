using System.Text;

namespace AiRag.Core.Chunking
{
    public sealed class TextChunker
    {
        private const string SEPARATOR = "\n\n";
        private readonly int _maxChars;
        private readonly int _overlapChars;

        public TextChunker(int maxChars = 1000, int overlapChars = 150)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxChars);
            ArgumentOutOfRangeException.ThrowIfNegative(overlapChars);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(overlapChars + SEPARATOR.Length, maxChars);
            _maxChars = maxChars;
            _overlapChars = overlapChars;
        }

        public IReadOnlyList<DocumentChunk> Split(string documentId, string title, string text)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(documentId);
            if (string.IsNullOrWhiteSpace(text))
            {
                return [];
            }
            var chunks = new List<DocumentChunk>();
            var current = new StringBuilder();
            foreach (var piece in SplitIntoPieces(text))
            {
                if (current.Length > 0 && current.Length + piece.Length + SEPARATOR.Length > _maxChars)
                {
                    var content = current.ToString();
                    chunks.Add(CreateChunk(documentId, title, chunks.Count, content));
                    current.Clear();
                    current.Append(TakeOverlap(content));
                }
                if (current.Length > 0)
                {
                    current.Append(SEPARATOR);
                }
                current.Append(piece);
            }
            if (current.Length > 0)
            {
                chunks.Add(CreateChunk(documentId, title, chunks.Count, current.ToString()));
            }
            return chunks;
        }

        private IEnumerable<string> SplitIntoPieces(string text)
        {
            var paragraphs = text.ReplaceLineEndings("\n").Split(SEPARATOR, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var pieceSize = _maxChars - _overlapChars - SEPARATOR.Length;
            foreach (var paragraph in paragraphs)
            {
                for (var start = 0; start < paragraph.Length; start += pieceSize)
                {
                    yield return paragraph.Substring(start, Math.Min(pieceSize, paragraph.Length - start));
                }
            }
        }

        private string TakeOverlap(string content)
        {
            return _overlapChars == 0 || content.Length <= _overlapChars ? string.Empty : content[^_overlapChars..];
        }

        private static DocumentChunk CreateChunk(string documentId, string title, int index, string content)
        {
            return new DocumentChunk($"{documentId}-{index:D4}", documentId, title, index, content.Trim());
        }
    }
}
