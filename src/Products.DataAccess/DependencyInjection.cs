using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Products.DataAccess.History;
using Products.DataAccess.Repositories;

namespace Products.DataAccess;

public static class DependencyInjection
{
    public const string DefaultConnectionStringName = "DefaultConnection";

    public static IServiceCollection AddDataAccess(
        this IServiceCollection services,
        string connectionStringName = DefaultConnectionStringName)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<ProductHistoryInterceptor>();

        // The connection string is resolved lazily so hosts (e.g. integration tests) can override configuration.
        services.AddDbContext<AppDbContext>((sp, options) => options
            .UseNpgsql(GetConnectionString(sp.GetRequiredService<IConfiguration>(), connectionStringName))
            .AddInterceptors(sp.GetRequiredService<ProductHistoryInterceptor>()));

        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IForbiddenPhraseRepository, ForbiddenPhraseRepository>();
        services.AddScoped<IProductHistoryRepository, ProductHistoryRepository>();

        return services;
    }

    public static async Task MigrateDatabaseAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();
    }

    private static string GetConnectionString(IConfiguration configuration, string name) =>
        configuration.GetConnectionString(name)
        ?? throw new InvalidOperationException($"Connection string '{name}' is not configured.");
}
