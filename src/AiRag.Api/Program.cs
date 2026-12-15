using AiRag.Api;
using AiRag.Azure;
using AiRag.Mcp;
using ModelContextProtocol.Protocol;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAiRag(builder.Configuration);
builder.Services.AddDocsAgent();
builder.Services.AddAiRagTelemetry(builder.Configuration);
builder.Services
    .AddMcpServer(options => options.ServerInfo = new Implementation { Name = "airag-docs", Version = "1.0.0" })
    .WithHttpTransport()
    .WithTools<DocsMcpTools>();
builder.Services.AddHostedService<SeedDocumentsService>();
builder.Services.AddProblemDetails();

var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapRagEndpoints();
app.MapAgentEndpoints();
app.MapMcp("/mcp");
app.Run();

public partial class Program
{
}
