using System.Windows;
using XboxControllerStation.Core.Localization;
using XboxControllerStation.Core.Settings;

namespace XboxControllerStation.App;

public partial class App : Application
{
    public static SettingsService Settings { get; } = new(new SettingsStore(SettingsStore.DefaultFilePath));

    public static LocalizationService Localization { get; } = new(AppStrings.ResourceManager, Settings.Current.Language);

    protected override void OnStartup(StartupEventArgs e)
    {
        Localization.LanguageChanged += (_, language) => Settings.Update(Settings.Current with { Language = language });
        base.OnStartup(e);
    }
}
