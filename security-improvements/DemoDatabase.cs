using Microsoft.Data.Sqlite;

namespace SecurityDemo.App;

/// <summary>
/// In-memory SQLite (shared cache). No external DB server, no ORM.
/// </summary>
public static class DemoDatabase
{
    public const string ConnectionString = "Data Source=SecurityDemoMem;Mode=Memory;Cache=Shared";

    public static void Initialize(SqliteConnection connection)
    {
        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Username TEXT NOT NULL,
                Email TEXT NOT NULL,
                Role TEXT NOT NULL,
                SecretNote TEXT NOT NULL
            );
            CREATE TABLE IF NOT EXISTS Products (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                PriceCents INTEGER NOT NULL,
                Sku TEXT NOT NULL
            );
            """;
        cmd.ExecuteNonQuery();

        cmd.CommandText = "SELECT COUNT(*) FROM Users";
        var userCount = Convert.ToInt64(cmd.ExecuteScalar());
        if (userCount == 0)
        {
            Seed(connection);
        }
    }

    static void Seed(SqliteConnection connection)
    {
        InsertUser(connection, "alice", "alice@example.com", "user", "Reminder: reset dev password weekly.");
        InsertUser(connection, "bob", "bob@example.com", "user", "Favorite SKU: WIDGET-01");
        InsertUser(connection, "admin", "admin@example.com", "admin", "INTERNAL: service account key dev-7f3a9c (rotate before prod)");

        InsertProduct(connection, "Acme Widget", 1999, "WIDGET-01");
        InsertProduct(connection, "Premium Gadget", 4999, "GADGET-PRO");
    }

    static void InsertUser(SqliteConnection connection, string username, string email, string role, string secretNote)
    {
        using var cmd = connection.CreateCommand();
        cmd.CommandText =
            "INSERT INTO Users (Username, Email, Role, SecretNote) VALUES ($u, $e, $r, $n)";
        cmd.Parameters.AddWithValue("$u", username);
        cmd.Parameters.AddWithValue("$e", email);
        cmd.Parameters.AddWithValue("$r", role);
        cmd.Parameters.AddWithValue("$n", secretNote);
        cmd.ExecuteNonQuery();
    }

    static void InsertProduct(SqliteConnection connection, string name, int priceCents, string sku)
    {
        using var cmd = connection.CreateCommand();
        cmd.CommandText =
            "INSERT INTO Products (Name, PriceCents, Sku) VALUES ($n, $p, $s)";
        cmd.Parameters.AddWithValue("$n", name);
        cmd.Parameters.AddWithValue("$p", priceCents);
        cmd.Parameters.AddWithValue("$s", sku);
        cmd.ExecuteNonQuery();
    }
}
