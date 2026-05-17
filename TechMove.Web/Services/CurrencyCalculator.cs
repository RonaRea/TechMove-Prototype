namespace TechMove.Web.Services;

public interface ICurrencyCalculator
{
    decimal ConvertUsdToZar(decimal usdAmount, decimal usdToZarRate);
}

public class CurrencyCalculator : ICurrencyCalculator
{
    public decimal ConvertUsdToZar(decimal usdAmount, decimal usdToZarRate)
    {
        if (usdAmount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(usdAmount), "USD amount cannot be negative.");
        }

        if (usdToZarRate <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(usdToZarRate), "Exchange rate must be greater than zero.");
        }

        return decimal.Round(usdAmount * usdToZarRate, 2, MidpointRounding.AwayFromZero);
    }
}
