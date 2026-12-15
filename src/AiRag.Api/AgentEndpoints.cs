using AiRag.Azure;
using AiRag.Core.Tools;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace AiRag.Api
{
    public sealed record AgentRequest(string Message);

    public sealed record AgentReply(string Reply);

    public static class AgentEndpoints
    {
        private const string ROUTE_AGENT = "/agent";
        private const string AGENT_NAME = "docs-agent";
        private const string AGENT_INSTRUCTIONS = """
            Eres un asistente técnico. Antes de responder preguntas sobre la documentación, usa la herramienta de búsqueda.
            Basa la respuesta en lo que devuelvan las herramientas y cita el documento de origen.
            Si las herramientas no devuelven nada útil, dilo claramente.
            """;

        public static IServiceCollection AddDocsAgent(this IServiceCollection services)
        {
            services.AddSingleton<AIAgent>(provider =>
            {
                var tools = provider.GetRequiredService<RagTools>();
                return provider.GetRequiredService<IChatClient>().AsAIAgent(
                    instructions: AGENT_INSTRUCTIONS,
                    name: AGENT_NAME,
                    tools:
                    [
                        AIFunctionFactory.Create(tools.SearchDocsAsync),
                        AIFunctionFactory.Create(GetCurrentDate)
                    ]);
            });
            return services;
        }

        public static IEndpointRouteBuilder MapAgentEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapPost(ROUTE_AGENT, RunAsync).WithSummary("Agente que decide cuándo consultar la documentación mediante herramientas");
            return app;
        }

        private static async Task<IResult> RunAsync(AgentRequest request, AiRagOptions options, IServiceProvider provider, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return Results.Problem("El campo message es obligatorio.", statusCode: StatusCodes.Status400BadRequest);
            }
            if (!options.UsesAzure)
            {
                return Results.Problem("El agente necesita un modelo con llamada a herramientas. Configura AiRag:Provider=Azure.", statusCode: StatusCodes.Status501NotImplemented);
            }
            var agent = provider.GetRequiredService<AIAgent>();
            var response = await agent.RunAsync(request.Message, cancellationToken: cancellationToken);
            return Results.Ok(new AgentReply(response.Text));
        }

        [System.ComponentModel.Description("Devuelve la fecha actual en formato ISO 8601 (UTC).")]
        private static string GetCurrentDate()
        {
            return DateTime.UtcNow.ToString("yyyy-MM-dd");
        }
    }
}
