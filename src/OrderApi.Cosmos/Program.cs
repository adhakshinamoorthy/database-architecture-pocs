using Microsoft.EntityFrameworkCore;
using OrderApi.Cosmos.Data;
using OrderApi.Cosmos.Repositories;
using OrderApi.Cosmos.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var cosmosEndpoint = builder.Configuration["Cosmos:AccountEndpoint"] ?? "https://localhost:8081";
var cosmosKey = builder.Configuration["Cosmos:AccountKey"];
if (string.IsNullOrWhiteSpace(cosmosKey))
{
    throw new InvalidOperationException(
        "Missing Cosmos account key. Set Cosmos__AccountKey or use dotnet user-secrets.");
}

var cosmosDatabaseName = builder.Configuration["Cosmos:DatabaseName"] ?? "orderdb_cosmos";

builder.Services.AddDbContext<CosmosOrderDbContext>(options =>
    options.UseCosmos(cosmosEndpoint, cosmosKey, cosmosDatabaseName));

builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // GET /openapi/v1.json

    // Dev convenience only: creates the Cosmos database + container (with the partition key
    // configured in CosmosOrderDbContext) straight from the EF model.
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<CosmosOrderDbContext>();
    db.Database.EnsureCreated();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
