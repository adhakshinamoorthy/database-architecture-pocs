using Microsoft.EntityFrameworkCore;
using OrderApi.Mssql.Data;
using OrderApi.Mssql.Repositories;
using OrderApi.Mssql.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var mssqlConnectionString = builder.Configuration.GetConnectionString("Mssql");
if (string.IsNullOrWhiteSpace(mssqlConnectionString))
{
    throw new InvalidOperationException(
        "Missing 'Mssql' connection string. Set ConnectionStrings__Mssql or use dotnet user-secrets.");
}

builder.Services.AddDbContext<MssqlOrderDbContext>(options =>
    options.UseSqlServer(mssqlConnectionString));

builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // GET /openapi/v1.json

    // Dev convenience only: creates the database + the temporal "orders" table (plus its
    // "OrdersHistory" companion table) straight from the C# model. For anything beyond a
    // POC, use Migrations instead - see this project's README, temporal tables have a few
    // extra rules around schema changes that make Migrations especially worth using here.
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<MssqlOrderDbContext>();
    db.Database.EnsureCreated();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
