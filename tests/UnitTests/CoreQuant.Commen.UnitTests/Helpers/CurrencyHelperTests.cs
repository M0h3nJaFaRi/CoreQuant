using System.Net;
using System.Text;
using Common.Framework.Helpers.Currency;

namespace CoreQuant.Commen.UnitTests.Helpers;

public sealed class CurrencyHelperTests : IDisposable
{
    public CurrencyHelperTests()
    {
        CurrencyHelper.ResetCacheForTesting();
        CurrencyHelper.RemoteJsonUrl = null;
        CurrencyHelper.UseHttpClient(null);
    }

    public void Dispose()
    {
        CurrencyHelper.ResetCacheForTesting();
        CurrencyHelper.RemoteJsonUrl = null;
        CurrencyHelper.UseHttpClient(null);
    }

    [Fact]
    public void GetEmbeddedDefaults_ContainsIran()
    {
        var defaults = CurrencyHelper.GetEmbeddedDefaults();

        Assert.Contains(defaults, c => c.CurrencyCode == "IRR");
    }

    [Fact]
    public async Task GetAllCurrenciesAsync_WithoutRemoteUrl_UsesEmbeddedDefaults()
    {
        var currencies = await CurrencyHelper.GetAllCurrenciesAsync();

        Assert.Contains(currencies, c => c.CurrencyCode == "USD");
    }

    [Fact]
    public async Task LoadFromRemoteJsonAsync_WithMockClient_ReturnsRemoteData()
    {
        const string json = """
            [
              {"CountryName":"Testland","CurrencyCode":"TST","CurrencyName":"Test","Symbol":"T"}
            ]
            """;

        CurrencyHelper.UseHttpClient(new HttpClient(new StubHttpHandler(json)));

        var loaded = await CurrencyHelper.LoadFromRemoteJsonAsync("https://example.test/currencies.json");

        Assert.Single(loaded);
        Assert.Equal("TST", loaded[0].CurrencyCode);
    }

    private sealed class StubHttpHandler(string jsonBody) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(jsonBody, Encoding.UTF8, "application/json")
            };

            return Task.FromResult(response);
        }
    }
}