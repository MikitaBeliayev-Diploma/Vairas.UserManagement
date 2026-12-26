namespace Vairas.UserManagement.Configuration;

public static class TelemetryConfiguration
{
    public static IServiceCollection AddServiceTelemetry(this IServiceCollection services, IConfiguration configuration)
    {
        var exportToCollector = !string.IsNullOrWhiteSpace(configuration[ConfigurationConstants.OtlpEndpointKey]);
        // Service Bus publish and process spans join the trace of the operation that caused the message.
        AppContext.SetSwitch("Azure.Experimental.EnableActivitySource", true);
        services
            .AddOpenTelemetry()
            .ConfigureResource(resource => resource.AddService(TelemetryConstants.ServiceName))
            .WithTracing(tracing =>
            {
                tracing
                    .AddSource(TelemetryConstants.ServiceBusSource)
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddSource(TelemetryConstants.SourceName);
                if (exportToCollector)
                {
                    tracing.AddOtlpExporter();
                }
            })
            .WithMetrics(metrics =>
            {
                metrics
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddMeter(TelemetryConstants.SourceName);
                if (exportToCollector)
                {
                    metrics.AddOtlpExporter();
                }
            });
        return services;
    }
}
