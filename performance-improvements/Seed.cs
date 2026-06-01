namespace PerformanceDemo.App;

public static class Seed
{
    public static void Populate(DemoContext db)
    {
        if (db.Customers.Any()) return;

        var rng = new Random(42);
        var countries = new[] { "GB", "DE", "US", "FR", "ES" };
        var skus = Enumerable.Range(1, 50).Select(i => $"SKU-{i:000}").ToArray();

        var customers = Enumerable.Range(1, 200)
            .Select(i => new Customer
            {
                Name = $"Customer {i}",
                Country = countries[rng.Next(countries.Length)]
            })
            .ToList();

        db.Customers.AddRange(customers);
        db.SaveChanges();

        foreach (var customer in customers)
        {
            var orderCount = rng.Next(2, 12);
            for (var o = 0; o < orderCount; o++)
            {
                var order = new Order
                {
                    CustomerId = customer.Id,
                    PlacedAtUtc = DateTime.UtcNow.AddDays(-rng.Next(0, 365)),
                    Status = rng.NextDouble() < 0.8 ? "shipped" : "open"
                };
                db.Orders.Add(order);
                db.SaveChanges();

                var itemCount = rng.Next(1, 8);
                for (var k = 0; k < itemCount; k++)
                {
                    db.OrderItems.Add(new OrderItem
                    {
                        OrderId = order.Id,
                        Sku = skus[rng.Next(skus.Length)],
                        Quantity = rng.Next(1, 5),
                        UnitPriceMinor = rng.Next(500, 12000)
                    });
                }
            }
        }
        db.SaveChanges();
    }
}
