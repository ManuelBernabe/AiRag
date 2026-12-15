namespace AiRag.Core.Storage
{
    public static class ReciprocalRankFusion
    {
        public const int RANK_CONSTANT = 60;

        public static IReadOnlyList<KeyValuePair<string, double>> Fuse(params IReadOnlyList<string>[] rankings)
        {
            var scores = new Dictionary<string, double>();
            foreach (var ranking in rankings)
            {
                for (var position = 0; position < ranking.Count; position++)
                {
                    scores[ranking[position]] = scores.GetValueOrDefault(ranking[position]) + 1.0 / (RANK_CONSTANT + position + 1);
                }
            }
            return scores.OrderByDescending(s => s.Value).ThenBy(s => s.Key, StringComparer.Ordinal).ToList();
        }
    }
}
