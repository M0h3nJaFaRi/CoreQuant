using Common.Framework.Extentions.DateTimes;

namespace CoreQuant.Commen.UnitTests.Helpers;

public sealed class DateTimeExtensionsShamsiTests
{
    [Fact]
    public void ToShamsiDate_WithNull_ReturnsNull()
    {
        DateTime? value = null;

        Assert.Null(value.ToShamsiDate());
    }

    [Fact]
    public void ToShamsiDate_WithMinValue_ReturnsNull()
    {
        Assert.Null(DateTime.MinValue.ToShamsiDate());
    }

    [Fact]
    public void ToShamsiDate_WithKnownGregorianDate_ReturnsExpectedShamsi()
    {
        var gregorian = new DateTime(2024, 3, 20, 0, 0, 0, DateTimeKind.Utc);

        var shamsi = gregorian.ToShamsiDate();

        Assert.Equal("1403/01/01", shamsi);
    }

    [Fact]
    public void ToShamsiDate_WithCustomFormat_IncludesPersianMonthName()
    {
        var gregorian = new DateTime(2024, 3, 20, 0, 0, 0, DateTimeKind.Utc);

        var formatted = gregorian.ToShamsiDate("yyyy/MM/dd MMMM");

        Assert.Equal("1403/01/01 فروردین", formatted);
    }
}