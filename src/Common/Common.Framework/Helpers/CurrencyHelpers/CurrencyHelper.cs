namespace Common.Framework.Helpers.Currency;

/// <summary>
/// Provides helper methods for retrieving and querying country currency information.
/// </summary>
/// <remarks>
/// <para>
/// By default, currency data is loaded from an embedded JSON catalog (<c>default-currencies.json</c>)
/// so the library does not depend on external network availability.
/// </para>
/// <para>
/// Set <see cref="RemoteJsonUrl"/> to optionally merge or replace data from a remote JSON endpoint.
/// Remote loading uses <see cref="UseHttpClient(HttpClient?)"/> when supplied; otherwise a short-lived
/// client is created per request. On remote failure, embedded defaults are returned.
/// </para>
/// </remarks>
public static partial class CurrencyHelper
{
}