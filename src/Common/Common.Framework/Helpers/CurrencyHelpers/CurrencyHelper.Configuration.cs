using System.Reflection;
using System.Text.Json;
using Common.Framework.Helpers.Currency.Contract;

namespace Common.Framework.Helpers.Currency;

/// <summary>
/// Configuration and shared resources for currency data retrieval.
/// </summary>
public static partial class CurrencyHelper
{
    private const string EmbeddedResourceName = "Common.Framework.Helpers.CurrencyHelpers.Data.default-currencies.json";

    private static readonly SemaphoreSlim InitializationLock = new(1, 1);
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private static HttpClient? _configuredHttpClient;
    private static Task<List<CurrencyInfo>>? _currencyTask;

    /// <summary>
    /// Optional remote JSON URL. When null or empty, only embedded defaults are used.
    /// When set, remote loading is attempted first and embedded defaults are used when it fails.
    /// </summary>
    public static string? RemoteJsonUrl { get; set; }

    /// <summary>
    /// Supplies an HTTP client for optional remote currency loading.
    /// When not configured, each remote request uses a short-lived <see cref="HttpClient"/> instance.
    /// Prefer a shared client from <c>IHttpClientFactory</c> at the application boundary when possible.
    /// </summary>
    public static void UseHttpClient(HttpClient? httpClient) => _configuredHttpClient = httpClient;

    /// <summary>
    /// Clears the in-memory currency cache. Intended for unit tests.
    /// </summary>
    internal static void ResetCacheForTesting() => _currencyTask = null;

    private static List<CurrencyInfo> LoadEmbeddedDefaults()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(EmbeddedResourceName)
            ?? throw new InvalidOperationException($"Embedded currency resource '{EmbeddedResourceName}' was not found.");

        var currencies = JsonSerializer.Deserialize<List<CurrencyInfo>>(stream, JsonOptions);
        return currencies ?? [];
    }

    private static HttpClient CreateHttpClient() => _configuredHttpClient ?? new HttpClient();

    private static bool ShouldDisposeHttpClient(HttpClient client) => ReferenceEquals(client, _configuredHttpClient) is false;
}