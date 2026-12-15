using AiRag.Core.Rag;
using Azure.Monitor.OpenTelemetry.AspNetCore;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace AiRag.Api
{
    public static class TelemetryExtensions
    {
        private const string SERVICE_NAME = "airag-api";
        private const string OTLP_ENDPOINT_VARIABLE = "OTEL_EXPORTER_OTLP_ENDPOINT";
        private const string APPLICATION_INSIGHTS_VARIABLE = "APPLICATIONINSIGHTS_CONNECTION_STRING";

        public static IServiceCollection AddAiRagTelemetry(this IServiceCollection services, IConfiguration configuration)
        {
            var telemetry = services.AddOpenTelemetry()
                .ConfigureResource(resource => resource.AddService(SERVICE_NAME))
                .WithTracing(tracing =>
                {
                    tracing.AddSource(RagTelemetry.SOURCE_NAME);
                    tracing.AddAspNetCoreInstrumentation();
                    tracing.AddHttpClientInstrumentation();
                    if (!string.IsNullOrWhiteSpace(configuration[OTLP_ENDPOINT_VARIABLE]))
                    {
                        tracing.AddOtlpExporter();
                    }
                });
            if (!string.IsNullOrWhiteSpace(configuration[APPLICATION_INSIGHTS_VARIABLE]))
            {
                telemetry.UseAzureMonitor();
            }
            return services;
        }
    }
}
