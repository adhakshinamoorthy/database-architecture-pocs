using Microsoft.EntityFrameworkCore;
using OrderApi.Supabase.Data;
using OrderApi.Supabase.Repositories;
using OrderApi.Supabase.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var supabaseConnectionString = builder.Configuration.GetConnectionString("Supabase");
if (string.IsNullOrWhiteSpace(supabaseConnectionString))
{
    throw new InvalidOperationException(
        "Missing 'Supabase' connection string. Set ConnectionStrings__Supabase or use dotnet user-secrets.");
}

builder.Services.AddDbContext<SupabaseOrderDbContext>(options =>
    options.UseNpgsql(supabaseConnectionString)
           .UseSnakeCaseNamingConvention());

builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // GET /openapi/v1.json

    // Dev convenience only: creates the schema straight from the C# model.
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<SupabaseOrderDbContext>();
    db.Database.EnsureCreated();

    // EF Core's fluent API has no concept of Row Level Security - that's applied here as
    // raw SQL. In a real project this belongs inside an EF Core migration instead.
    await db.Database.ExecuteSqlRawAsync(RowLevelSecurity.EnableOnOrders);
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
