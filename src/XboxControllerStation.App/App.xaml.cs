using System.Windows;
using XboxControllerStation.Core.Controllers;
using XboxControllerStation.Core.Localization;
using XboxControllerStation.Core.Mapping;
using XboxControllerStation.Core.Mouse;
using XboxControllerStation.Core.Settings;

namespace XboxControllerStation.App;

public partial class App : Application
{
    private ControllerPoller? _poller;

    public static SettingsService Settings { get; } = new(new SettingsStore(SettingsStore.DefaultFilePath));

    public static LocalizationService Localization { get; } = new(AppStrings.ResourceManager, Settings.Current.Language);

    public static ControllerService Controllers { get; } = new(new XInputNative(), TimeProvider.System);

    public static MouseService Mouse { get; } = new(new MouseNative());

    public static InputMapper Mapper { get; } = new(Controllers, Mouse, () => Settings.Current, TimeProvider.System);

    protected override void OnStartup(StartupEventArgs e)
    {
        Localization.LanguageChanged += (_, language) => Settings.Update(Settings.Current with { Language = language });

        _poller = new ControllerPoller(Controllers);
        _poller.Start();

        base.OnStartup(e);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _poller?.Dispose();
        Mouse.ReleaseAll();
        base.OnExit(e);
    }
}
