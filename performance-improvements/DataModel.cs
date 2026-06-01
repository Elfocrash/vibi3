using Microsoft.EntityFrameworkCore;

namespace PerformanceDemo.App;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Country { get; set; } = "";
    public List<Order> Orders { get; set; } = new();
}

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = default!;
    public DateTime PlacedAtUtc { get; set; }
    public string Status { get; set; } = "open";
    public List<OrderItem> Items { get; set; } = new();
}

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; } = default!;
    public string Sku { get; set; } = "";
    public int Quantity { get; set; }
    public int UnitPriceMinor { get; set; }
}

public class DemoContext(DbContextOptions<DemoContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
}
