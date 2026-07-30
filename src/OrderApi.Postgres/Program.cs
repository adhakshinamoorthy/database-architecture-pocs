using Microsoft.EntityFrameworkCore;
using OrderApi.Postgres.Data;
using OrderApi.Postgres.Repositories;
using OrderApi.Postgres.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var postgresConnectionString = builder.Configuration.GetConnectionString("Postgres");
if (string.IsNullOrWhiteSpace(postgresConnectionString))
{
    throw new InvalidOperationException(
        "Missing 'Postgres' connection string. Set ConnectionStrings__Postgres or use dotnet user-secrets.");
}

builder.Services.AddDbContext<PostgresOrderDbContext>(options =>
    options.UseNpgsql(postgresConnectionString));

builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // GET /openapi/v1.json

    // Dev convenience only: creates the database + applies the current model directly.
    // For anything beyond a POC, use migrations instead - see this project's README.
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<PostgresOrderDbContext>();
    db.Database.EnsureCreated();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
