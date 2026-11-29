namespace Common.Framework.Helpers.Currency;

/// <summary>
/// Provides methods for querying countries by currency code.
/// </summary>
public static partial class CurrencyHelper
{
    /// <summary>
    /// Gets the first country associated with the specified currency code.
    /// </summary>
    public static async Task<string?> GetCountryByCurrencyCodeAsync(string currencyCode, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(currencyCode))
            return null;

        var currencies = await GetAllCurrenciesAsync(cancellationToken);

        return currencies.FirstOrDefault(c => string.Equals(c.CurrencyCode, currencyCode, StringComparison.OrdinalIgnoreCase))?.CountryName;
    }

    /// <summary>
    /// Gets all countries associated with the specified currency code.
    /// </summary>
    public static async Task<IReadOnlyList<string>> GetCountriesByCurrencyCodeAsync(string currencyCode, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(currencyCode))
            return Array.Empty<string>();

        var currencies = await GetAllCurrenciesAsync(cancellationToken);

        return currencies.Where(c => string.Equals(c.CurrencyCode, currencyCode, StringComparison.OrdinalIgnoreCase))
                         .Select(c => c.CountryName)
                         .ToList()
                         .AsReadOnly();
    }
}