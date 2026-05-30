using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace TechMove.Web.Services.CurrencyStrategies;

public class OpenExchangeRateProvider(HttpClient httpClient, ILogger<OpenExchangeRateProvider> logger) : IExchangeRateProvider
{
    public string Name => "Open ER API";

    public async Task<decimal?> TryGetUsdToZarRateAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await httpClient.GetAsync("v6/latest/USD", cancellationToken);
            response.EnsureSuccessStatusCode();

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

            if (document.RootElement.TryGetProperty("rates", out var rates)
                && rates.TryGetProperty("ZAR", out var zarRate)
                && zarRate.TryGetDecimal(out var rate)
                && rate > 0)
            {
                return rate;
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            logger.LogWarning(ex, "Exchange-rate provider {Provider} failed.", Name);
        }

        return null;
    }
}
