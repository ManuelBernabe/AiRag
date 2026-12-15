namespace AiRag.Core.Storage
{
    public static class Bm25Scorer
    {
        private const double K1 = 1.2;
        private const double B = 0.75;

        public static IReadOnlyDictionary<string, double> Score(string query, IReadOnlyDictionary<string, string> documents)
        {
            var scores = new Dictionary<string, double>();
            if (documents.Count == 0)
            {
                return scores;
            }
            var tokenized = documents.ToDictionary(d => d.Key, d => Tokenizer.Tokenize(d.Value).ToList());
            var averageLength = tokenized.Values.Average(t => t.Count);
            foreach (var term in Tokenizer.Tokenize(query).Distinct())
            {
                var containing = tokenized.Count(t => t.Value.Contains(term));
                if (containing == 0)
                {
                    continue;
                }
                var idf = Math.Log(1 + (documents.Count - containing + 0.5) / (containing + 0.5));
                foreach (var (id, tokens) in tokenized)
                {
                    var frequency = tokens.Count(t => t == term);
                    if (frequency == 0)
                    {
                        continue;
                    }
                    var normalization = K1 * (1 - B + B * tokens.Count / averageLength);
                    scores[id] = scores.GetValueOrDefault(id) + idf * frequency * (K1 + 1) / (frequency + normalization);
                }
            }
            return scores;
        }
    }
}
