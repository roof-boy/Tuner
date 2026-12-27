using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;
using OpenTelemetry;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

namespace Tuner.ServiceDefaults
{
    public static class TunerDefaultsExtensions
    {
        // The name of the ActivitySource and Meter in Tuner.Infrastructure.
        private const string TunerSource = "Tuner";

        /// <summary>Traces, metrics and logs. OTLP is active when OTEL_EXPORTER_OTLP_ENDPOINT is set.</summary>
        public static TBuilder AddTunerDefaults<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
        {
            builder.Logging.AddJsonConsole(options =>
            {
                options.IncludeScopes = true;
                options.UseUtcTimestamp = true;
                options.TimestampFormat = "yyyy-MM-ddTHH:mm:ss.fffZ";
            });

            builder.Logging.AddOpenTelemetry(options =>
            {
                options.IncludeScopes = true;
                options.IncludeFormattedMessage = true;
            });

            var telemetry = builder.Services.AddOpenTelemetry()
                .WithTracing(tracing => tracing
                    .AddSource(TunerSource)
                    .AddAspNetCoreInstrumentation(options =>
                        // Probes run every few seconds and would bury everything else.
                        options.Filter = context => !context.Request.Path.StartsWithSegments("/health"))
                    .AddHttpClientInstrumentation()
                    .AddNpgsql()
                    .AddRedisInstrumentation())
                .WithMetrics(metrics => metrics
                    .AddMeter(TunerSource)
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddRuntimeInstrumentation());

            if (!string.IsNullOrWhiteSpace(builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"]))
            {
                telemetry.UseOtlpExporter();
            }

            return builder;
        }
    }
}
