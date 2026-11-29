using XboxControllerStation.Core.Localization;
using XboxControllerStation.Core.Settings;

namespace XboxControllerStation.Core.Tests.Settings;

public class AppSettingsTests
{
    [Fact]
    public void Default_HasDocumentedValues()
    {
        var settings = AppSettings.Default;

        Assert.Equal(5, settings.CursorSensitivity);
        Assert.Equal(24, settings.DeadZonePercent);
        Assert.Equal(5, settings.ScrollSpeed);
        Assert.Equal(Language.English, settings.Language);
    }

    [Theory]
    [InlineData(1, 0, 1, Language.English)]
    [InlineData(10, 50, 10, Language.Russian)]
    [InlineData(7, 30, 3, Language.Russian)]
    public void Normalize_ValidValues_KeepsThem(int cursor, int deadZone, int scroll, Language language)
    {
        var settings = new AppSettings(cursor, deadZone, scroll, language);

        Assert.Equal(settings, settings.Normalize());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    public void Normalize_CursorSensitivityOutOfRange_ReplacesOnlyIt(int value)
    {
        var settings = new AppSettings(value, 30, 3, Language.Russian);

        Assert.Equal(settings with { CursorSensitivity = 5 }, settings.Normalize());
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(51)]
    public void Normalize_DeadZoneOutOfRange_ReplacesOnlyIt(int value)
    {
        var settings = new AppSettings(7, value, 3, Language.Russian);

        Assert.Equal(settings with { DeadZonePercent = 24 }, settings.Normalize());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    public void Normalize_ScrollSpeedOutOfRange_ReplacesOnlyIt(int value)
    {
        var settings = new AppSettings(7, 30, value, Language.Russian);

        Assert.Equal(settings with { ScrollSpeed = 5 }, settings.Normalize());
    }

    [Fact]
    public void Normalize_UndefinedLanguage_ReplacesWithEnglish()
    {
        var settings = new AppSettings(7, 30, 3, (Language)42);

        Assert.Equal(settings with { Language = Language.English }, settings.Normalize());
    }
}
