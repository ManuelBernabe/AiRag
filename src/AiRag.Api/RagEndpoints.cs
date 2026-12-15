using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;
using System.Text.Json;
using AiRag.Core.Rag;

namespace AiRag.Api
{
    public sealed record IngestRequest(string Id, string Title, string Text);

    public sealed record IngestResponse(string Id, int Chunks);

    public sealed record AskRequest(string Question);

    public static class RagEndpoints
    {
        private const string ROUTE_DOCUMENTS = "/documents";
        private const string ROUTE_SEARCH = "/search";
        private const string ROUTE_ASK = "/ask";
        private const string ROUTE_ASK_STREAM = "/ask/stream";
        private const string EVENT_CITATIONS = "citations";
        private const string EVENT_DELTA = "delta";
        private const string EVENT_DONE = "done";

        public static IEndpointRouteBuilder MapRagEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapPost(ROUTE_DOCUMENTS, IngestAsync).WithSummary("Trocea, vectoriza e indexa un documento");
            app.MapGet(ROUTE_SEARCH, SearchAsync).WithSummary("Devuelve los fragmentos más relevantes para una consulta");
            app.MapPost(ROUTE_ASK, AskAsync).WithSummary("Responde una pregunta citando los fragmentos utilizados");
            app.MapPost(ROUTE_ASK_STREAM, AskStreamAsync).WithSummary("Igual que /ask, pero emite las citas y la respuesta por Server-Sent Events");
            return app;
        }

        private static async Task<IResult> IngestAsync(IngestRequest request, RagService rag, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Id) || string.IsNullOrWhiteSpace(request.Text))
            {
                return Results.Problem("Los campos id y text son obligatorios.", statusCode: StatusCodes.Status400BadRequest);
            }
            var chunks = await rag.IngestAsync(request.Id, request.Title ?? request.Id, request.Text, cancellationToken);
            return Results.Ok(new IngestResponse(request.Id, chunks));
        }

        private static async Task<IResult> SearchAsync(string q, RagService rag, CancellationToken cancellationToken, int? top = null)
        {
            if (string.IsNullOrWhiteSpace(q))
            {
                return Results.Problem("El parámetro q es obligatorio.", statusCode: StatusCodes.Status400BadRequest);
            }
            return Results.Ok(await rag.SearchAsync(q, top, cancellationToken));
        }

        private static async Task<IResult> AskAsync(AskRequest request, RagService rag, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Question))
            {
                return Results.Problem("El campo question es obligatorio.", statusCode: StatusCodes.Status400BadRequest);
            }
            return Results.Ok(await rag.AskAsync(request.Question, cancellationToken));
        }

        private static async Task<IResult> AskStreamAsync(AskRequest request, RagService rag, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Question))
            {
                return Results.Problem("El campo question es obligatorio.", statusCode: StatusCodes.Status400BadRequest);
            }
            var answer = await rag.AskStreamingAsync(request.Question, cancellationToken);
            return TypedResults.ServerSentEvents(ToEventsAsync(answer, cancellationToken));
        }

        private static async IAsyncEnumerable<SseItem<string>> ToEventsAsync(RagStreamingAnswer answer, [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            yield return new SseItem<string>(JsonSerializer.Serialize(answer.Citations, JsonSerializerOptions.Web), EVENT_CITATIONS);
            await foreach (var delta in answer.Deltas.WithCancellation(cancellationToken))
            {
                yield return new SseItem<string>(delta, EVENT_DELTA);
            }
            yield return new SseItem<string>(string.Empty, EVENT_DONE);
        }
    }
}
