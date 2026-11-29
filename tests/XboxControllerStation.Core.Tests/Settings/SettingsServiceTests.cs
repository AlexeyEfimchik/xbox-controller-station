using XboxControllerStation.Core.Localization;
using XboxControllerStation.Core.Settings;

namespace XboxControllerStation.Core.Tests.Settings;

public sealed class SettingsServiceTests : IDisposable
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
    public void Current_ContainsLoadedValues()
    {
        var saved = new AppSettings(8, 10, 2, Language.Russian);
        new SettingsStore(FilePath).Save(saved);

        var service = new SettingsService(new SettingsStore(FilePath));

        Assert.Equal(saved, service.Current);
    }

    [Fact]
    public void Update_NewValues_SavesAndRaisesChanged()
    {
        var service = new SettingsService(new SettingsStore(FilePath));
        AppSettings? received = null;
        service.Changed += (_, settings) => received = settings;
        var updated = AppSettings.Default with { CursorSensitivity = 9 };

        service.Update(updated);

        Assert.Equal(updated, service.Current);
        Assert.Equal(updated, received);
        Assert.Equal(updated, new SettingsStore(FilePath).Load());
    }

    [Fact]
    public void Update_EqualValues_DoesNotSaveOrRaiseChanged()
    {
        var service = new SettingsService(new SettingsStore(FilePath));
        var raised = false;
        service.Changed += (_, _) => raised = true;

        service.Update(AppSettings.Default);

        Assert.False(raised);
        Assert.False(File.Exists(FilePath));
    }

    [Fact]
    public void Update_OutOfRangeValues_NormalizesThem()
    {
        var service = new SettingsService(new SettingsStore(FilePath));

        service.Update(new AppSettings(99, 10, 2, Language.Russian));

        Assert.Equal(new AppSettings(AppSettings.DefaultCursorSensitivity, 10, 2, Language.Russian), service.Current);
    }
}
