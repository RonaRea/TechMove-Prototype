using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TechMove.Core.Dtos;
using TechMove.Web.Data;
using TechMove.Web.Services.CurrencyStrategies;

namespace TechMove.Tests;

public class ApiWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private SqliteConnection? connection;

    protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
    {
        builder.UseEnvironment("IntegrationTesting");

        builder.ConfigureAppConfiguration((_, configBuilder) =>
        {
            configBuilder.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ApplyMigrations"] = "false",
                ["JwtAuth:Issuer"] = "TechMove.Api.Tests",
                ["JwtAuth:Audience"] = "TechMove.Tests",
                ["JwtAuth:SigningKey"] = "integration-test-signing-key-with-32-chars",
                ["JwtAuth:ExpirationMinutes"] = "30",
                ["ServiceAuthentication:Username"] = "integration-client",
                ["ServiceAuthentication:Password"] = "Integration!Client1"
            });
        });

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<TechMoveDbContext>>();
            services.RemoveAll<DbContextOptions>();
            services.RemoveAll<Microsoft.EntityFrameworkCore.Infrastructure.IDbContextOptionsConfiguration<TechMoveDbContext>>();
            services.RemoveAll<TechMoveDbContext>();
            services.RemoveAll<IExchangeRateProvider>();

            connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            services.AddDbContext<TechMoveDbContext>(options => options.UseSqlite(connection));
            services.AddSingleton<IExchangeRateProvider, TestExchangeRateProvider>();

            var serviceProvider = services.BuildServiceProvider();
            using var scope = serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<TechMoveDbContext>();
            dbContext.Database.EnsureCreated();
        });
    }

    public async Task<HttpClient> CreateAuthenticatedClientAsync()
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/token", new TokenRequest
        {
            Username = "integration-client",
            Password = "Integration!Client1"
        });

        response.EnsureSuccessStatusCode();
        var token = await response.Content.ReadFromJsonAsync<TokenResponse>()
            ?? throw new InvalidOperationException("Authentication token response was empty.");

        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token.AccessToken);
        return client;
    }

    public Task InitializeAsync() => Task.CompletedTask;

    public new Task DisposeAsync()
    {
        connection?.Dispose();
        return Task.CompletedTask;
    }

    private sealed class TestExchangeRateProvider : IExchangeRateProvider
    {
        public string Name => "Integration test provider";

        public Task<decimal?> TryGetUsdToZarRateAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult<decimal?>(18.75m);
        }
    }
}