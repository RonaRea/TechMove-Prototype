namespace TechMove.Web.Services.CurrencyStrategies;

public interface IExchangeRateProvider
{
    string Name { get; }

    Task<decimal?> TryGetUsdToZarRateAsync(CancellationToken cancellationToken = default);
}
