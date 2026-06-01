using Microsoft.EntityFrameworkCore;
using PerformanceDemo.App;

// A small API with deliberate performance problems. The exercise is to
// measure, find them with your agent, and fix them with evidence.

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<DemoContext>(o => o.UseSqlite("Data Source=demo.db"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DemoContext>();
    db.Database.EnsureCreated();
    Seed.Populate(db);
}

// N+1: load orders, then for each order load its items in a separate query.
// Also no paging: returns the entire orders table.
app.MapGet("/api/orders", (DemoContext db) =>
{
    var orders = db.Orders.ToList();
    var result = new List<object>();
    foreach (var o in orders)
    {
        var items = db.OrderItems.Where(i => i.OrderId == o.Id).ToList();
        result.Add(new
        {
            o.Id,
            o.PlacedAtUtc,
            o.Status,
            ItemCount = items.Count,
            TotalMinor = items.Sum(i => i.Quantity * i.UnitPriceMinor)
        });
    }
    return Results.Json(result);
});

// In-memory filtering: pulls every customer into memory, then filters.
app.MapGet("/api/customers/by-country", (string country, DemoContext db) =>
{
    var all = db.Customers.ToList();
    var matched = all.Where(c => c.Country == country.ToUpperInvariant()).ToList();
    return Results.Json(matched);
});

// Sync over async: blocks a thread on .Result.
app.MapGet("/api/orders/{id:int}/total", (int id, DemoContext db) =>
{
    var items = db.OrderItems.Where(i => i.OrderId == id).ToListAsync().Result;
    if (items.Count == 0) return Results.NotFound();
    var total = items.Sum(i => i.Quantity * i.UnitPriceMinor);
    return Results.Ok(new { orderId = id, totalMinor = total });
});

// String concatenation in a hot loop. Slow on larger inputs.
app.MapGet("/api/skus/csv", (DemoContext db) =>
{
    var items = db.OrderItems.Select(i => i.Sku).ToList();
    var csv = "";
    foreach (var s in items)
    {
        csv += s + ",";
    }
    return Results.Text(csv);
});

app.Run();
