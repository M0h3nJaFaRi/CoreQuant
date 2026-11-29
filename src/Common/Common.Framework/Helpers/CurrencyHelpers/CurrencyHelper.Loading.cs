using System.Text.Json;
using Common.Framework.Helpers.Currency.Contract;

namespace Common.Framework.Helpers.Currency;

/// <summary>
/// Methods for initializing and loading currency data.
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
    /// Loads currency data from the configured remote JSON URL when set; otherwise returns embedded defaults.
    /// This method does not modify the shared cache.
    /// </summary>
    public static async Task<List<CurrencyInfo>> LoadFromJsonAsync(CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(RemoteJsonUrl))
            return LoadEmbeddedDefaults();

        try
        {
            return await LoadFromRemoteJsonAsync(RemoteJsonUrl, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return LoadEmbeddedDefaults();
        }
    }

    /// <summary>
    /// Loads currency information from the specified remote JSON URL.
    /// Falls back to embedded defaults when the request fails.
    /// This method does not modify the shared cache.
    /// </summary>
    public static async Task<List<CurrencyInfo>> LoadFromRemoteJsonAsync(string jsonUrl, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(jsonUrl))
            throw new ArgumentException("JSON URL cannot be null or empty.", nameof(jsonUrl));

        var httpClient = CreateHttpClient();
        var disposeClient = ShouldDisposeHttpClient(httpClient);

        try
        {
            using var response = await httpClient.GetAsync(jsonUrl, cancellationToken);
            response.EnsureSuccessStatusCode();

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);

            var currencies = await JsonSerializer.DeserializeAsync<List<CurrencyInfo>>(stream, JsonOptions, cancellationToken);
            return currencies?.Count > 0 ? currencies : LoadEmbeddedDefaults();
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            throw new InvalidOperationException($"Failed to load currency data from {jsonUrl}.", ex);
        }
        finally
        {
            if (disposeClient)
                httpClient.Dispose();
        }
    }

    /// <summary>
    /// Returns the built-in currency catalog shipped with Common.Framework.
    /// </summary>
    public static IReadOnlyList<CurrencyInfo> GetEmbeddedDefaults() => LoadEmbeddedDefaults();

    /// <summary>
    /// Retrieves all currencies, loading and caching them when necessary.
    /// Uses embedded defaults by default; honors <see cref="RemoteJsonUrl"/> when configured.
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