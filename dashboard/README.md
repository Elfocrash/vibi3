# Dashboard demo

A small instrumented HTTP API. Your job in the exercise is to build a custom
dashboard on top of the telemetry it emits.

## Getting started (.NET path)

The demo targets **.NET 10** (`net10.0`).

```bash
cd demos/dashboard
dotnet run
```

The API starts on `http://localhost:5080`. Try a few endpoints to generate
traffic:

```bash
curl http://localhost:5080/api/orders
curl http://localhost:5080/api/orders/slow
curl http://localhost:5080/api/orders/flaky
curl -X POST http://localhost:5080/api/orders
```

By default, the app exports OTLP/gRPC to `http://localhost:4317`. To see
anything, run a backend that listens on that port. The simplest option is the
standalone **Aspire dashboard** in Docker:

```bash
docker run --rm -it \
  -p 18888:18888 \
  -p 4317:18889 \
  -p 4318:18890 \
  --name aspire-dashboard \
  -e DOTNET_DASHBOARD_UNSECURED_ALLOW_ANONYMOUS=true \
  mcr.microsoft.com/dotnet/aspire-dashboard:latest
```

Then open `http://localhost:18888`, generate traffic, and watch traces and
metrics flow in. Metrics are exported periodically, so give them a few seconds
after sending requests.

If you prefer **Jaeger**, **Grafana Tempo**, **Honeycomb**, or another OTLP
backend, set `DashboardDemo__OtlpEndpoint` when you run the app:

```bash
DashboardDemo__OtlpEndpoint=http://localhost:4317 dotnet run
```

The demo uses this project-specific setting instead of the generic
`OTEL_EXPORTER_OTLP_ENDPOINT` so IDE-level OpenTelemetry settings cannot
silently redirect the telemetry away from your dashboard.

## What you have to work with

- `/api/orders`: healthy baseline.
- `/api/orders/slow`: deliberately slow (150 to 800 ms) so you have a real
  latency signal to put on a dashboard.
- `/api/orders/flaky`: returns 502 about 25% of the time so you have an
  error rate signal.
- `/api/orders` POST: increments a domain counter
  (`dashboard_demo.orders_placed`).

The custom counters live in `Program.cs` under `Telemetry`. Add more if your
dashboard wants them.

## Node alternative

If you'd rather practice in Node, scaffold an Express app with the
`@opentelemetry/sdk-node` package and point its OTLP exporter at the same
local port. The exercise is the same: emit telemetry, build a UI on top.

A minimal starting prompt for your agent:

```text
Create a small Express API with three endpoints (healthy, slow, flaky) that
emits OpenTelemetry traces and metrics over OTLP to http://localhost:4317.
Use @opentelemetry/sdk-node and add at least one custom counter for a domain
event.
```

## Next

Open the
[Dashboard exercise](../../workshop-docs/content/docs/exercises/dashboard.mdx)
in the docs and follow the steps.
