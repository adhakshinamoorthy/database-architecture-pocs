using Microsoft.EntityFrameworkCore;
using OrderApi.Mongo.Data;
using OrderApi.Mongo.Repositories;
using OrderApi.Mongo.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var mongoConnectionString = builder.Configuration.GetConnectionString("Mongo")
    ?? "mongodb://localhost:27017";
var mongoDatabaseName = builder.Configuration["MongoDatabaseName"] ?? "orderdb_mongo";

builder.Services.AddDbContext<MongoOrderDbContext>(options =>
    options.UseMongoDB(mongoConnectionString, mongoDatabaseName));

builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // GET /openapi/v1.json
}

// No EnsureCreated() step here on purpose: MongoDB creates the "orders" collection
// automatically the first time a document is written to it. There is no schema to set up
// up front, which is one of the biggest day-to-day differences from Postgres.

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
