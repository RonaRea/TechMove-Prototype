using Microsoft.Extensions.Logging;

using TechMove.Web.Services.CurrencyStrategies;

namespace TechMove.Web.Services;

public interface ICurrencyExchangeService
{
    Task<decimal> GetUsdToZarRateAsync(CancellationToken cancellationToken = default);
}

public class CurrencyExchangeService(IEnumerable<IExchangeRateProvider> providers, ILogger<CurrencyExchangeService> logger) : ICurrencyExchangeService
{
    public async Task<decimal> GetUsdToZarRateAsync(CancellationToken cancellationToken = default)
    {
        foreach (var provider in providers)
        {
            var rate = await provider.TryGetUsdToZarRateAsync(cancellationToken);
            if (rate is > 0)
            {
                logger.LogInformation("Using USD/ZAR exchange rate from {Provider}.", provider.Name);
                return rate.Value;
            }
        }

        throw new InvalidOperationException("No USD/ZAR exchange-rate provider returned a valid rate.");
    }
}
