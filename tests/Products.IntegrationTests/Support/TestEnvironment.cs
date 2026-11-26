using Microsoft.AspNetCore.Mvc.Testing;
using Npgsql;
using Refit;
using Reqnroll;
using Reqnroll.BoDi;
using Testcontainers.PostgreSql;

namespace Products.IntegrationTests.Support;

/// <summary>
/// Provides one PostgreSQL database and one in-process API host for the whole test run,
/// and gives every scenario an empty database and fresh Refit clients.
/// </summary>
/// <remarks>
/// If <see cref="ExternalDatabaseVariable"/> is set (e.g. when the tests run inside docker compose),
/// that database is used; otherwise a throwaway PostgreSQL container is started with Testcontainers.
/// </remarks>
[Binding]
public sealed class TestEnvironment(IObjectContainer container)
{
    private const string ExternalDatabaseVariable = "TESTS_DATABASE_CONNECTION_STRING";

    private static PostgreSqlContainer? _container;
    private static string _connectionString = null!;
    private static WebApplicationFactory<Program> _factory = null!;

    [BeforeTestRun]
    public static async Task StartAsync()
    {
        _connectionString = Environment.GetEnvironmentVariable(ExternalDatabaseVariable)
            ?? await StartContainerAsync();

        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseSetting("ConnectionStrings:DefaultConnection", _connectionString));

        // Creating a client starts the host, which applies the EF Core migrations.
        _factory.CreateClient().Dispose();
    }

    [AfterTestRun]
    public static async Task StopAsync()
    {
        await _factory.DisposeAsync();
        if (_container is not null)
        {
            await _container.DisposeAsync();
        }
    }

    [BeforeScenario]
    public static async Task ResetDatabaseAsync()
    {
        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(
            "TRUNCATE TABLE products, product_history, forbidden_phrases RESTART IDENTITY;", connection);
        await command.ExecuteNonQueryAsync();
    }

    [BeforeScenario]
    public void RegisterApiClients()
    {
        var client = _factory.CreateClient();
        container.RegisterInstanceAs(RestService.For<IProductsApi>(client));
        container.RegisterInstanceAs(RestService.For<IForbiddenPhrasesApi>(client));
    }

    private static async Task<string> StartContainerAsync()
    {
        _container = new PostgreSqlBuilder("postgres:17-alpine").Build();
        await _container.StartAsync();
        return _container.GetConnectionString();
    }
}
