using XboxControllerStation.Core.Localization;
using XboxControllerStation.Core.Settings;

namespace XboxControllerStation.Core.Tests.Settings;

public sealed class SettingsStoreTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "xcs-tests", Guid.NewGuid().ToString("N"));

    private string FilePath => Path.Combine(_folder, "settings.json");

    public void Dispose()
    {
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }

    [Fact]
    public void DefaultFilePath_IsInLocalAppData()
    {
        var expected = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "XboxControllerStation",
            "settings.json");

        Assert.Equal(expected, SettingsStore.DefaultFilePath);
    }

    [Fact]
    public void Load_MissingFile_ReturnsDefaults()
    {
        var store = new SettingsStore(FilePath);

        Assert.Equal(AppSettings.Default, store.Load());
    }

    [Fact]
    public void Save_ThenLoad_ReturnsSavedValues()
    {
        var store = new SettingsStore(FilePath);
        var settings = new AppSettings(8, 10, 2, Language.Russian);

        Assert.True(store.Save(settings));

        Assert.Equal(settings, store.Load());
    }

    [Fact]
    public void Save_MissingFolder_CreatesIt()
    {
        var store = new SettingsStore(FilePath);

        store.Save(AppSettings.Default);

        Assert.True(File.Exists(FilePath));
    }

    [Theory]
    [InlineData("")]
    [InlineData("not json")]
    [InlineData("{ \"cursorSensitivity\": ")]
    [InlineData("{ \"cursorSensitivity\": \"fast\" }")]
    [InlineData("{ \"language\": \"German\" }")]
    [InlineData("[]")]
    [InlineData("null")]
    public void Load_InvalidContent_ReturnsDefaults(string content)
    {
        WriteFile(content);

        Assert.Equal(AppSettings.Default, new SettingsStore(FilePath).Load());
    }

    [Fact]
    public void Load_MissingProperty_UsesDefaultForIt()
    {
        WriteFile("""{ "cursorSensitivity": 8, "scrollSpeed": 2, "language": "Russian" }""");

        var settings = new SettingsStore(FilePath).Load();

        Assert.Equal(new AppSettings(8, AppSettings.DefaultDeadZonePercent, 2, Language.Russian), settings);
    }

    [Fact]
    public void Load_OutOfRangeValues_ReplacesThemWithDefaults()
    {
        WriteFile("""{ "cursorSensitivity": 99, "deadZonePercent": 10, "scrollSpeed": 0, "language": "Russian" }""");

        var settings = new SettingsStore(FilePath).Load();

        Assert.Equal(
            new AppSettings(AppSettings.DefaultCursorSensitivity, 10, AppSettings.DefaultScrollSpeed, Language.Russian),
            settings);
    }

    [Fact]
    public void Save_WritesCamelCaseJsonWithLanguageAsString()
    {
        new SettingsStore(FilePath).Save(new AppSettings(8, 10, 2, Language.Russian));

        var json = File.ReadAllText(FilePath);

        Assert.Contains("\"cursorSensitivity\": 8", json);
        Assert.Contains("\"deadZonePercent\": 10", json);
        Assert.Contains("\"scrollSpeed\": 2", json);
        Assert.Contains("\"language\": \"Russian\"", json);
    }

    [Fact]
    public void Save_ImpossiblePath_ReturnsFalse()
    {
        Directory.CreateDirectory(_folder);
        var blockingFile = Path.Combine(_folder, "blocker");
        File.WriteAllText(blockingFile, "");
        var store = new SettingsStore(Path.Combine(blockingFile, "settings.json"));

        Assert.False(store.Save(AppSettings.Default));
    }

    private void WriteFile(string content)
    {
        Directory.CreateDirectory(_folder);
        File.WriteAllText(FilePath, content);
    }
}
