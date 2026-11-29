using System.ComponentModel;
using Common.Framework.Extentions.Enums;

namespace CoreQuant.Commen.UnitTests.Helpers;

public sealed class EnumExtensionsGetDescriptionTests
{
    private enum SampleStatus
    {
        [Description("پیش‌نویس")]
        Draft = 0,

        Active = 1
    }

    [Fact]
    public void GetDescription_WhenAttributePresent_ReturnsDescription()
    {
        Assert.Equal("پیش‌نویس", SampleStatus.Draft.GetDescription());
    }

    [Fact]
    public void GetDescription_WhenAttributeMissing_ReturnsEnumName()
    {
        Assert.Equal("Active", SampleStatus.Active.GetDescription());
    }
}