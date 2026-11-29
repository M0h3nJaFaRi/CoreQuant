using System.Text.Json;
using Common.Framework.Helpers.Currency.Contract;

namespace Common.Framework.Helpers.Currency;

/// <summary>
/// Provides methods for initializing and loading currency data.
/// </summary>
public static partial class CurrencyHelper
{
    /// <summary>
    /// Initializes the currency data cache.
    /// Concurrent initialization requests share the same loading operation.
    /// </summary>
    public static async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await GetAllCurrenciesAsync(cancellationToken);
    }

    /// <summary>
    /// Loads currency information directly from the remote JSON file.
    /// This method does not modify the shared cache.
    /// </summary>
    public static async Task<List<CurrencyInfo>> LoadFromJsonAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await HttpClient.GetAsync(JsonFileUrl, cancellationToken);

            response.EnsureSuccessStatusCode();

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);

            var currencies = await JsonSerializer.DeserializeAsync<List<CurrencyInfo>>(stream, JsonOptions, cancellationToken);

            return currencies ?? [];
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            throw new InvalidOperationException($"Failed to load currency data from {JsonFileUrl}.", ex);
        }
    }

    /// <summary>
    /// Retrieves all currencies, loading and caching them when necessary.
    /// </summary>
    public static async Task<IReadOnlyList<CurrencyInfo>> GetAllCurrenciesAsync(CancellationToken cancellationToken = default)
    {
        if (_currencyTask == null)
        {
            await InitializationLock.WaitAsync(cancellationToken);

            try
            {
                _currencyTask ??= LoadFromJsonAsync(cancellationToken);
            }
            finally
            {
                InitializationLock.Release();
            }
        }

        try
        {
            var currencies = await _currencyTask.WaitAsync(cancellationToken);

            return currencies.AsReadOnly();
        }
        catch
        {
            await InitializationLock.WaitAsync(CancellationToken.None);

            try
            {
                _currencyTask = null;
            }
            finally
            {
                InitializationLock.Release();
            }

            throw;
        }
    }
}