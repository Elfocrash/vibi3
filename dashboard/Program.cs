using System.Diagnostics;
using System.Diagnostics.Metrics;
using OpenTelemetry.Exporter;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

// A small instrumented API. The exercise is to build a custom dashboard on top
// of the telemetry this app emits.

var builder = WebApplication.CreateBuilder(args);

const string serviceName = "dashboard-demo";
var otlpEndpoint = builder.Configuration["DashboardDemo:OtlpEndpoint"] ?? "http://localhost:4317";

void ConfigureOtlpExporter(OtlpExporterOptions options)
{
    options.Endpoint = new Uri(otlpEndpoint);
    options.Protocol = OtlpExportProtocol.Grpc;
}

builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r.AddService(serviceName))
    .WithTracing(t => t
        .AddSource(Telemetry.ActivitySource.Name)
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddOtlpExporter(ConfigureOtlpExporter))
    .WithMetrics(m => m
        .AddMeter(Telemetry.Meter.Name)
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddRuntimeInstrumentation()
        .AddOtlpExporter(ConfigureOtlpExporter));

builder.Services.AddSingleton<OrderService>();

var app = builder.Build();

app.MapGet("/", () => "Dashboard demo. Try /api/orders, /api/orders/slow, /api/orders/flaky.");

app.MapGet("/api/orders", (OrderService orders) => orders.List());

// Deliberately slow to give you a latency signal worth dashboarding.
app.MapGet("/api/orders/slow", async (OrderService orders) =>
{
    using var activity = Telemetry.ActivitySource.StartActivity("orders.slow");
    await Task.Delay(Random.Shared.Next(150, 800));
    return orders.List();
});

// Deliberately flaky to give you an error rate signal.
app.MapGet("/api/orders/flaky", (OrderService orders) =>
{
    Telemetry.RequestsCounter.Add(1, new KeyValuePair<string, object?>("endpoint", "flaky"));

    if (Random.Shared.NextDouble() < 0.25)
    {
        Telemetry.ErrorsCounter.Add(1);
        return Results.Problem("Simulated upstream failure", statusCode: 502);
    }

    return Results.Json(orders.List());
});

app.MapPost("/api/orders", (OrderService orders) =>
{
    var id = orders.Place();
    Telemetry.OrdersPlacedCounter.Add(1);
    return Results.Created($"/api/orders/{id}", new { id });
});

app.Run();

internal static class Telemetry
{
    public static readonly ActivitySource ActivitySource = new("DashboardDemo");
    public static readonly Meter Meter = new("DashboardDemo");

    public static readonly Counter<long> RequestsCounter =
        Meter.CreateCounter<long>("dashboard_demo.requests", "{request}", "Requests served, tagged by endpoint");

    public static readonly Counter<long> ErrorsCounter =
        Meter.CreateCounter<long>("dashboard_demo.errors", "{error}", "Simulated errors");

    public static readonly Counter<long> OrdersPlacedCounter =
        Meter.CreateCounter<long>("dashboard_demo.orders_placed", "{order}", "Orders placed (a domain metric)");
}

internal sealed class OrderService
{
    private readonly List<int> _orders = Enumerable.Range(1, 5).ToList();
    private readonly Lock _gate = new();

    public IReadOnlyList<int> List()
    {
        lock (_gate) return _orders.ToArray();
    }

    public int Place()
    {
        lock (_gate)
        {
            var id = _orders.Count + 1;
            _orders.Add(id);
            return id;
        }
    }
}
