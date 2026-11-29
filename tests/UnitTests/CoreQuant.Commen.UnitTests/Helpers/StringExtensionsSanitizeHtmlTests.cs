using Common.Framework.Extentions.Strings;

namespace CoreQuant.Commen.UnitTests.Helpers;

public sealed class StringExtensionsSanitizeHtmlTests
{
    [Fact]
    public void SanitizeHtml_RemovesScriptAndEncodesTags()
    {
        const string input = "<p>Hello</p><script>alert(1)</script>";

        var result = input.SanitizeHtml();

        Assert.DoesNotContain("<script", result, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("&lt;p&gt;Hello&lt;/p&gt;", result, StringComparison.Ordinal);
    }

    [Fact]
    public void SanitizeHtml_EncodesAngleBrackets()
    {
        const string input = "<img src=x onerror=alert(1)>";

        var result = input.SanitizeHtml();

        Assert.DoesNotContain("<img", result, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("&lt;", result, StringComparison.Ordinal);
        Assert.Contains("&gt;", result, StringComparison.Ordinal);
    }

    [Fact]
    public void SanitizeHtml_WithEmptyString_ReturnsEmpty()
    {
        Assert.Equal(string.Empty, string.Empty.SanitizeHtml());
    }
}