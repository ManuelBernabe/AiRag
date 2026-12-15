using System.Text.Json;
using AiRag.Azure;
using AiRag.Core.Rag;
using AiRag.Eval;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.AI.Evaluation;
using Microsoft.Extensions.AI.Evaluation.Quality;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddAiRag(builder.Configuration);
using var host = builder.Build();

var options = host.Services.GetRequiredService<AiRagOptions>();
var rag = host.Services.GetRequiredService<RagService>();
var chunks = await host.Services.GetRequiredService<DocumentSeeder>().SeedAsync(options.SeedFolder);
var datasetPath = Path.Combine(AppContext.BaseDirectory, "dataset.json");
var cases = JsonSerializer.Deserialize<List<EvalCase>>(await File.ReadAllTextAsync(datasetPath), JsonSerializerOptions.Web) ?? [];

Console.WriteLine($"Proveedor: {options.Provider} | fragmentos indexados: {chunks} | casos: {cases.Count}");
Console.WriteLine();

var chatConfiguration = options.UsesAzure ? new ChatConfiguration(host.Services.GetRequiredService<IChatClient>()) : null;
var results = new List<EvalResult>();
foreach (var evalCase in cases)
{
    var answer = await rag.AskAsync(evalCase.Question);
    var rank = answer.Citations.FirstOrDefault(c => c.DocumentId == evalCase.ExpectedDocumentId)?.Number;
    double? groundedness = null;
    double? relevance = null;
    if (chatConfiguration is not null)
    {
        var context = string.Join("\n\n", answer.Citations.Select(c => c.Content));
        groundedness = await Scorer.ScoreAsync(new GroundednessEvaluator(), GroundednessEvaluator.GroundednessMetricName, evalCase.Question, answer.Answer, chatConfiguration, new GroundednessEvaluatorContext(context));
        relevance = await Scorer.ScoreAsync(new RelevanceEvaluator(), RelevanceEvaluator.RelevanceMetricName, evalCase.Question, answer.Answer, chatConfiguration);
    }
    results.Add(new EvalResult(evalCase.Question, rank, groundedness, relevance));
    Console.WriteLine($"{(rank is null ? "FALLO" : $"OK #{rank}"),-8} {Scorer.Format(groundedness),-6} {Scorer.Format(relevance),-6} {evalCase.Question}");
}

Console.WriteLine();
var hitRate = results.Count == 0 ? 0 : results.Count(r => r.Rank is not null) / (double)results.Count;
var top1Rate = results.Count == 0 ? 0 : results.Count(r => r.Rank == 1) / (double)results.Count;
Console.WriteLine($"Recuperación: documento esperado entre los resultados {hitRate:P0} | en primera posición {top1Rate:P0}");
if (chatConfiguration is null)
{
    Console.WriteLine("Groundedness y relevancia no evaluadas: necesitan un modelo (AiRag:Provider=Azure).");
}
else
{
    Console.WriteLine($"Groundedness media: {Scorer.Format(results.Average(r => r.Groundedness))} | relevancia media: {Scorer.Format(results.Average(r => r.Relevance))} (escala 1-5)");
}
return hitRate >= EvalThresholds.MIN_HIT_RATE ? 0 : 1;
