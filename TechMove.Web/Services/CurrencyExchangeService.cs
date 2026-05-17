using System.Text.Json;

namespace TechMove.Web.Services;

public interface ICurrencyExchangeService
{
    Task<decimal> GetUsdToZarRateAsync(CancellationToken cancellationToken = default);
}

public class CurrencyExchangeService(HttpClient httpClient, ILogger<CurrencyExchangeService> logger) : ICurrencyExchangeService
{
    private const decimal FallbackUsdToZarRate = 18.50m;

    public async Task<decimal> GetUsdToZarRateAsync(CancellationToken cancellationToken = default)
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
            logger.LogWarning(ex, "Could not retrieve live USD/ZAR exchange rate. Using fallback rate.");
        }

        return FallbackUsdToZarRate;
    }
}
