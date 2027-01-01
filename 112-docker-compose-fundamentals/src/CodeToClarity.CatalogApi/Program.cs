using Npgsql;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

var postgresConnectionString = builder.Configuration["ConnectionStrings:Postgres"]
    ?? throw new InvalidOperationException("Missing ConnectionStrings:Postgres");
var redisConnectionString = builder.Configuration["ConnectionStrings:Redis"]
    ?? throw new InvalidOperationException("Missing ConnectionStrings:Redis");

builder.Services.AddSingleton(_ => NpgsqlDataSource.Create(postgresConnectionString));
builder.Services.AddSingleton<IConnectionMultiplexer>(_ =>
    ConnectionMultiplexer.Connect(redisConnectionString));

var app = builder.Build();

await using (var initSource = app.Services.GetRequiredService<NpgsqlDataSource>())
await using (var cmd = initSource.CreateCommand(
    """
    CREATE TABLE IF NOT EXISTS products (
        id SERIAL PRIMARY KEY,
        name TEXT NOT NULL,
        created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
    );
    """))
{
    await cmd.ExecuteNonQueryAsync();
}

app.MapGet("/health", async (NpgsqlDataSource db, IConnectionMultiplexer redis) =>
{
    await using var cmd = db.CreateCommand("SELECT 1;");
    var dbResult = await cmd.ExecuteScalarAsync();
    var redisPing = await redis.GetDatabase().PingAsync();

    return Results.Ok(new
    {
        status = "healthy",
        postgres = Convert.ToInt32(dbResult) == 1 ? "connected" : "error",
        redisLatencyMs = Math.Round(redisPing.TotalMilliseconds, 2)
    });
});

app.MapPost("/products", async (ProductInput input, NpgsqlDataSource db, IConnectionMultiplexer redis) =>
{
    await using var cmd = db.CreateCommand("INSERT INTO products (name) VALUES ($1) RETURNING id;");
    cmd.Parameters.AddWithValue(input.Name);
    var insertedId = Convert.ToInt32(await cmd.ExecuteScalarAsync());

    await redis.GetDatabase().KeyDeleteAsync("products:count");
    return Results.Created($"/products/{insertedId}", new { id = insertedId, input.Name });
});

app.MapGet("/products", async (NpgsqlDataSource db, IConnectionMultiplexer redis) =>
{
    var cache = redis.GetDatabase();
    var cachedCount = await cache.StringGetAsync("products:count");

    var items = new List<object>();
    await using var cmd = db.CreateCommand("SELECT id, name, created_at FROM products ORDER BY id;");
    await using var reader = await cmd.ExecuteReaderAsync();
    while (await reader.ReadAsync())
    {
        items.Add(new
        {
            id = reader.GetInt32(0),
            name = reader.GetString(1),
            createdAt = reader.GetDateTime(2)
        });
    }

    if (!cachedCount.HasValue)
    {
        await cache.StringSetAsync("products:count", items.Count, TimeSpan.FromMinutes(5));
    }

    return Results.Ok(new
    {
        cachedCount = cachedCount.HasValue ? (int)cachedCount : items.Count,
        cacheHit = cachedCount.HasValue,
        items
    });
});

app.Run();

public sealed record ProductInput(string Name);
