using AiRag.Azure;
using AiRag.Core.Rag;
using AiRag.Mcp;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Protocol;

var builder = Host.CreateApplicationBuilder(args);
builder.Logging.AddConsole(options => options.LogToStandardErrorThreshold = LogLevel.Trace);
builder.Services.AddAiRag(builder.Configuration);
builder.Services
    .AddMcpServer(options => options.ServerInfo = new Implementation { Name = "airag-docs", Version = "1.0.0" })
    .WithStdioServerTransport()
    .WithTools<DocsMcpTools>();

var host = builder.Build();
var options = host.Services.GetRequiredService<AiRagOptions>();
await host.Services.GetRequiredService<DocumentSeeder>().SeedAsync(options.SeedFolder);
await host.RunAsync();
