using System.Text.Json;
using Common.Framework.Helpers.Currency.Contract;

namespace Common.Framework.Helpers.Currency;

/// <summary>
/// Contains configuration and shared resources for currency data retrieval.
/// </summary>
public static partial class CurrencyHelper
{
    private static readonly HttpClient HttpClient = new();
    private static readonly SemaphoreSlim InitializationLock = new(1, 1);
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };
    private static Task<List<CurrencyInfo>>? _currencyTask;
    private static string JsonFileUrl => "https://raw.githubusercontent.com/CsharpGalaxy/ExtensionsTools/refs/heads/main/CsharpGalaxy.LibraryExtension.Data/Iran/Provinces/currency-codes.json";
}