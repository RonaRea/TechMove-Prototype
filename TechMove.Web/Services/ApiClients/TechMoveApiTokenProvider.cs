using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using TechMove.Core.Dtos;

namespace TechMove.Web.Services.ApiClients;

public interface ITechMoveApiTokenProvider
{
    Task<string> GetAccessTokenAsync(CancellationToken cancellationToken = default);
}

public class TechMoveApiTokenProvider(
    IHttpClientFactory httpClientFactory,
    IOptions<ApiClientOptions> options) : ITechMoveApiTokenProvider
{
    private readonly SemaphoreSlim refreshLock = new(1, 1);
    private string? accessToken;
    private DateTime expiresAtUtc = DateTime.MinValue;

    public async Task<string> GetAccessTokenAsync(CancellationToken cancellationToken = default)
    {
        if (IsTokenValid())
        {
            return accessToken!;
        }

        await refreshLock.WaitAsync(cancellationToken);
        try
        {
            if (IsTokenValid())
            {
                return accessToken!;
            }

            var client = httpClientFactory.CreateClient("TechMoveApiAuth");
            var config = options.Value;
            var response = await client.PostAsJsonAsync(config.TokenEndpoint, new TokenRequest
            {
                Username = config.ServiceUsername,
                Password = config.ServicePassword
            }, cancellationToken);

            response.EnsureSuccessStatusCode();
            var token = await response.Content.ReadFromJsonAsync<TokenResponse>(cancellationToken: cancellationToken)
                ?? throw new InvalidOperationException("The API token response was empty.");

            accessToken = token.AccessToken;
            expiresAtUtc = token.ExpiresAtUtc;
            return accessToken;
        }
        finally
        {
            refreshLock.Release();
        }
    }

    private bool IsTokenValid()
    {
        return !string.IsNullOrWhiteSpace(accessToken)
            && expiresAtUtc > DateTime.UtcNow.AddMinutes(1);
    }
}