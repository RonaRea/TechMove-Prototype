namespace TechMove.Web.Services.CurrencyStrategies;

public class FallbackExchangeRateProvider : IExchangeRateProvider
{
    private const decimal FallbackUsdToZarRate = 18.50m;

    public string Name => "Cached fallback rate";

    public Task<decimal?> TryGetUsdToZarRateAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult<decimal?>(FallbackUsdToZarRate);
    }
}
