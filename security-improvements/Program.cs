using Microsoft.Data.Sqlite;
using SecurityDemo.App;

// Intentionally vulnerable demo API for security exercises. Do not deploy as-is.

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();

// Shared in-memory SQLite: keep one open connection so the database is not discarded.
var dbConnection = new SqliteConnection(DemoDatabase.ConnectionString);
dbConnection.Open();
DemoDatabase.Initialize(dbConnection);
builder.Services.AddSingleton(dbConnection);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// --- Relatively safe baseline (parameterized) ---
app.MapGet("/api/users", (SqliteConnection db) =>
    {
        using var cmd = db.CreateCommand();
        cmd.CommandText = "SELECT Id, Username, Email, Role FROM Users ORDER BY Id";
        using var reader = cmd.ExecuteReader();
        return Results.Json(ReadUsersPublic(reader));
    })
    .WithName("ListUsers");

app.MapGet("/api/products", (SqliteConnection db) =>
    {
        using var cmd = db.CreateCommand();
        cmd.CommandText = "SELECT Id, Name, PriceCents, Sku FROM Products ORDER BY Id";
        using var reader = cmd.ExecuteReader();
        var list = new List<ProductDto>();
        while (reader.Read())
        {
            list.Add(new ProductDto(
                ColInt32(reader, "Id"),
                ColString(reader, "Name"),
                ColInt32(reader, "PriceCents"),
                ColString(reader, "Sku")));
        }

        return Results.Json(list);
    })
    .WithName("ListProducts");

// SQL injection: user input concatenated into SQL.
app.MapGet("/api/users/search", (string q, SqliteConnection db) =>
    {
        using var cmd = db.CreateCommand();
        cmd.CommandText =
            $"SELECT Id, Username, Email, Role FROM Users WHERE Username LIKE '%{q}%' OR Email LIKE '%{q}%'";
        using var reader = cmd.ExecuteReader();
        return Results.Json(ReadUsersPublic(reader));
    })
    .WithName("SearchUsersVulnerable");

// SQL injection: arbitrary predicate fragment appended to WHERE.
app.MapGet("/api/users/filter", (string where, SqliteConnection db) =>
    {
        using var cmd = db.CreateCommand();
        cmd.CommandText = "SELECT Id, Username, Email, Role FROM Users WHERE " + where;
        using var reader = cmd.ExecuteReader();
        return Results.Json(ReadUsersPublic(reader));
    })
    .WithName("FilterUsersVulnerable");

// IDOR / over-exposure: any caller can read another user's SecretNote by id.
app.MapGet("/api/users/{id:int}", (int id, SqliteConnection db) =>
    {
        using var cmd = db.CreateCommand();
        cmd.CommandText =
            "SELECT Id, Username, Email, Role, SecretNote FROM Users WHERE Id = $id";
        cmd.Parameters.AddWithValue("$id", id);
        using var reader = cmd.ExecuteReader();
        if (!reader.Read())
            return Results.NotFound();

        return Results.Json(new UserFullDto(
            ColInt32(reader, "Id"),
            ColString(reader, "Username"),
            ColString(reader, "Email"),
            ColString(reader, "Role"),
            ColString(reader, "SecretNote")));
    })
    .WithName("GetUserByIdExposesSecrets");

// Trusts client-supplied identity header (no auth).
app.MapGet("/api/me", (HttpRequest request, SqliteConnection db) =>
    {
        if (!request.Headers.TryGetValue("X-User-Id", out var raw) ||
            !int.TryParse(raw.ToString(), out var id))
        {
            return Results.BadRequest(new { error = "Send header X-User-Id with a numeric user id." });
        }

        using var cmd = db.CreateCommand();
        cmd.CommandText =
            "SELECT Id, Username, Email, Role, SecretNote FROM Users WHERE Id = $id";
        cmd.Parameters.AddWithValue("$id", id);
        using var reader = cmd.ExecuteReader();
        if (!reader.Read())
            return Results.NotFound();

        return Results.Json(new UserFullDto(
            ColInt32(reader, "Id"),
            ColString(reader, "Username"),
            ColString(reader, "Email"),
            ColString(reader, "Role"),
            ColString(reader, "SecretNote")));
    })
    .WithName("MeTrustsHeader");

// SQL injection on insert + information disclosure in errors.
app.MapPost("/api/users/register", async (RegisterBody body, SqliteConnection db) =>
    {
        try
        {
            using var cmd = db.CreateCommand();
            cmd.CommandText =
                $"INSERT INTO Users (Username, Email, Role, SecretNote) VALUES ('{body.Username}', '{body.Email}', 'user', '')";
            await cmd.ExecuteNonQueryAsync();
            return Results.Created($"/api/users/search?q={Uri.EscapeDataString(body.Username)}", null);
        }
        catch (Exception ex)
        {
            return Results.BadRequest(new { detail = ex.ToString() });
        }
    })
    .WithName("RegisterUserVulnerable");

// Open redirect: unvalidated return URL.
app.MapGet("/api/login/continue", (string returnUrl) => Results.Redirect(returnUrl))
    .WithName("LoginContinueOpenRedirect");

app.Run();

static int ColInt32(SqliteDataReader r, string name) => r.GetInt32(r.GetOrdinal(name));

static string ColString(SqliteDataReader r, string name) => r.GetString(r.GetOrdinal(name));

static List<UserPublicDto> ReadUsersPublic(SqliteDataReader reader)
{
    var list = new List<UserPublicDto>();
    while (reader.Read())
    {
        list.Add(new UserPublicDto(
            ColInt32(reader, "Id"),
            ColString(reader, "Username"),
            ColString(reader, "Email"),
            ColString(reader, "Role")));
    }

    return list;
}

internal record UserPublicDto(int Id, string Username, string Email, string Role);

internal record UserFullDto(int Id, string Username, string Email, string Role, string SecretNote);

internal record ProductDto(int Id, string Name, int PriceCents, string Sku);

internal record RegisterBody(string Username, string Email);
