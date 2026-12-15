namespace AiRag.Core.Rag
{
    public sealed class DocumentSeeder
    {
        private static readonly string[] SEARCH_PATTERNS = ["*.md", "*.txt"];
        private readonly RagService _rag;

        public DocumentSeeder(RagService rag)
        {
            _rag = rag;
        }

        public async Task<int> SeedAsync(string? folder, CancellationToken cancellationToken = default)
        {
            var resolved = ResolveFolder(folder);
            if (resolved is null)
            {
                return 0;
            }
            var total = 0;
            foreach (var file in SEARCH_PATTERNS.SelectMany(p => Directory.EnumerateFiles(resolved, p, SearchOption.AllDirectories)).Order())
            {
                var text = await File.ReadAllTextAsync(file, cancellationToken);
                var documentId = Path.GetFileNameWithoutExtension(file);
                total += await _rag.IngestAsync(documentId, ExtractTitle(text, documentId), text, cancellationToken);
            }
            return total;
        }

        public static string? ResolveFolder(string? folder)
        {
            if (string.IsNullOrWhiteSpace(folder))
            {
                return null;
            }
            if (Path.IsPathRooted(folder))
            {
                return Directory.Exists(folder) ? folder : null;
            }
            for (var current = new DirectoryInfo(AppContext.BaseDirectory); current is not null; current = current.Parent)
            {
                var candidate = Path.Combine(current.FullName, folder);
                if (Directory.Exists(candidate))
                {
                    return candidate;
                }
            }
            return null;
        }

        private static string ExtractTitle(string text, string fallback)
        {
            var heading = text.Split('\n').FirstOrDefault(l => l.StartsWith("# ", StringComparison.Ordinal));
            return heading is null ? fallback : heading[2..].Trim();
        }
    }
}
