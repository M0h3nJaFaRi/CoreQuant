namespace Common.Framework.Helpers.Currency.Contract;

/// <summary>
/// Represents currency information associated with a country.
/// </summary>
public class CurrencyInfo
{
    /// <summary>
    /// Gets or sets the country name.
    /// </summary>
    public string CountryName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the ISO currency code.
    /// </summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the currency name.
    /// </summary>
    public string CurrencyName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the currency symbol.
    /// </summary>
    public string Symbol { get; set; } = string.Empty;
}