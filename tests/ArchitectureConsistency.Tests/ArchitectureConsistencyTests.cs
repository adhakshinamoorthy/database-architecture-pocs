using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArchitectureConsistency.Tests;

public sealed class ArchitectureConsistencyTests
{
    private static readonly Assembly[] ProviderAssemblies =
    [
        typeof(OrderApi.Postgres.Models.Order).Assembly,
        typeof(OrderApi.Mongo.Models.Order).Assembly,
        typeof(OrderApi.Cosmos.Models.Order).Assembly,
        typeof(OrderApi.Mssql.Models.Order).Assembly,
        typeof(OrderApi.MySql.Models.Order).Assembly,
        typeof(OrderApi.Supabase.Models.Order).Assembly
    ];

    [Fact]
    public void Solution_contains_six_distinct_provider_implementations()
    {
        Assert.Equal(6, ProviderAssemblies.Select(assembly => assembly.GetName().Name).Distinct().Count());
    }

    [Fact]
    public void Every_provider_preserves_the_same_layered_api_shape()
    {
        foreach (var assembly in ProviderAssemblies)
        {
            var types = assembly.GetTypes();
            var projectName = assembly.GetName().Name;

            Assert.Contains(types, type => typeof(DbContext).IsAssignableFrom(type) && !type.IsAbstract);
            Assert.Contains(types, type => typeof(ControllerBase).IsAssignableFrom(type) && !type.IsAbstract);
            Assert.Contains(types, type => type.IsInterface && type.Name == "IOrderRepository");
            Assert.Contains(types, type => type.IsInterface && type.Name == "IOrderService");
            Assert.Contains(types, type => type.Namespace == $"{projectName}.Models" && type.Name == "Order");
        }
    }

    [Fact]
    public void Every_provider_uses_the_same_order_status_contract()
    {
        var expected = Enum.GetNames<OrderApi.Postgres.Models.OrderStatus>();
        var providerStatusTypes = ProviderAssemblies
            .Select(assembly => assembly.GetType($"{assembly.GetName().Name}.Models.OrderStatus"))
            .ToArray();

        Assert.All(providerStatusTypes, statusType =>
        {
            Assert.NotNull(statusType);
            Assert.Equal(expected, Enum.GetNames(statusType));
        });
    }
}
