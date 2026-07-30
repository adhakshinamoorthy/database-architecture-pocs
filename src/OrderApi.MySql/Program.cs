using Microsoft.EntityFrameworkCore;
using OrderApi.MySql.Data;
using OrderApi.MySql.Repositories;
using OrderApi.MySql.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("MySql")
    ?? throw new InvalidOperationException("Missing 'MySql' connection string.");

builder.Services.AddDbContext<MySqlOrderDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // GET /openapi/v1.json

    // Dev convenience only: creates the database + applies the current model directly.
    // For anything beyond a POC, use `dotnet ef migrations add` + `dotnet ef database update`.
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<MySqlOrderDbContext>();
    db.Database.EnsureCreated();

    // EF Core's fluent API has no first-class way to declare a MySQL FULLTEXT index,
    // so it's created here with raw SQL. In a real project this would live inside an
    // EF Core migration's Up() method instead.
    await db.Database.ExecuteSqlRawAsync(FullTextSearch.CreateIndexOnNotes);
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
