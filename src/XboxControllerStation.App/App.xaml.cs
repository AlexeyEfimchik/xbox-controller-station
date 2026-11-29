using System.Windows;
using XboxControllerStation.App.Notifications;
using XboxControllerStation.App.Tray;
using XboxControllerStation.Core.Controllers;
using XboxControllerStation.Core.Localization;
using XboxControllerStation.Core.Mapping;
using XboxControllerStation.Core.Mouse;
using XboxControllerStation.Core.Settings;

namespace XboxControllerStation.App;

public partial class App : Application
{
    private ControllerPoller? _poller;
    private TrayIcon? _tray;

    public static SettingsService Settings { get; } = new(new SettingsStore(SettingsStore.DefaultFilePath));

    public static LocalizationService Localization { get; } = new(AppStrings.ResourceManager, Settings.Current.Language);

    public static ControllerService Controllers { get; } = new(new XInputNative(), TimeProvider.System);

    public static MouseService Mouse { get; } = new(new MouseNative());

    public static InputMapper Mapper { get; } = new(Controllers, Mouse, () => Settings.Current, TimeProvider.System);

    public static EmulationToggle Toggle { get; } = new(Controllers, Mapper);

    public static bool IsExiting { get; private set; }

    public void ShowMainWindow()
    {
        MainWindow.Show();
        if (MainWindow.WindowState == WindowState.Minimized)
        {
            MainWindow.WindowState = WindowState.Normal;
        }

        MainWindow.Activate();
    }

    public void ExitApplication()
    {
        IsExiting = true;
        Shutdown();
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        Localization.LanguageChanged += (_, language) => Settings.Update(Settings.Current with { Language = language });
        Toggle.Toggled += (_, enabled) => ToastNotifier.Show(
            Localization[AppStrings.AppTitle],
            Localization[enabled ? AppStrings.EmulationOnNotification : AppStrings.EmulationOffNotification]);

        _tray = new TrayIcon(ShowMainWindow, ExitApplication);
        _tray.SetEmulationEnabled(Mapper.IsEmulationEnabled);
        UpdateTrayTexts();
        Localization.LanguageChanged += (_, _) => UpdateTrayTexts();
        Toggle.Toggled += (_, enabled) => Dispatcher.BeginInvoke(() => _tray.SetEmulationEnabled(enabled));

        _poller = new ControllerPoller(Controllers);
        _poller.Start();

        base.OnStartup(e);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _poller?.Dispose();
        Mouse.ReleaseAll();
        _tray?.Dispose();
        base.OnExit(e);
    }

    private void UpdateTrayTexts() =>
        _tray?.SetTexts(Localization[AppStrings.AppTitle], Localization[AppStrings.ExitButton]);
}
