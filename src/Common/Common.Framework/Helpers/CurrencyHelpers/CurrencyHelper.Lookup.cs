namespace Common.Framework.Helpers.Currency;

/// <summary>
/// Provides lookup methods for retrieving currency information by country.
/// </summary>
public static partial class CurrencyHelper
{
    /// <summary>
    /// Gets the currency code associated with a country.
    /// </summary>
    public static async Task<string?> GetCurrencyCodeByCountryAsync(string countryName, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(countryName))
            return null;

        var currencies = await GetAllCurrenciesAsync(cancellationToken);

        return currencies.FirstOrDefault(c => string.Equals(c.CountryName, countryName, StringComparison.OrdinalIgnoreCase))?.CurrencyCode;
    }

    /// <summary>
    /// Gets the currency name associated with a country.
    /// </summary>
    public static async Task<string?> GetCurrencyNameByCountryAsync(string countryName, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(countryName))
            return null;

        var currencies = await GetAllCurrenciesAsync(cancellationToken);

        return currencies.FirstOrDefault(c => string.Equals(c.CountryName, countryName, StringComparison.OrdinalIgnoreCase))?.CurrencyName;
    }

    /// <summary>
    /// Gets the currency symbol associated with a country.
    /// </summary>
    public static async Task<string?> GetCurrencySymbolByCountryAsync(string countryName, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(countryName))
            return null;

        var currencies = await GetAllCurrenciesAsync(cancellationToken);

        return currencies.FirstOrDefault(c => string.Equals(c.CountryName, countryName, StringComparison.OrdinalIgnoreCase))?.Symbol;
    }
}