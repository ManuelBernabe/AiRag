using Microsoft.Extensions.AI.Evaluation;

namespace AiRag.Eval
{
    public sealed record EvalCase(string Question, string ExpectedDocumentId);

    public sealed record EvalResult(string Question, int? Rank, double? Groundedness, double? Relevance);

    public static class EvalThresholds
    {
        public const double MIN_HIT_RATE = 0.8;
    }

    public static class Scorer
    {
        public static async Task<double?> ScoreAsync(IEvaluator evaluator, string metricName, string question, string answer, ChatConfiguration chatConfiguration, params EvaluationContext[] context)
        {
            var result = await evaluator.EvaluateAsync(question, answer, chatConfiguration, context);
            return result.Get<NumericMetric>(metricName).Value;
        }

        public static string Format(double? value)
        {
            return value is null ? "-" : value.Value.ToString("0.0");
        }
    }
}
