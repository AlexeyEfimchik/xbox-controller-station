using System.Resources;

namespace XboxControllerStation.Core.Localization;

public static class AppStrings
{
    public static ResourceManager ResourceManager { get; } =
        new("XboxControllerStation.Core.Localization.AppStrings", typeof(AppStrings).Assembly);

    public const string AppTitle = nameof(AppTitle);
    public const string EmulationOnNotification = nameof(EmulationOnNotification);
    public const string EmulationOffNotification = nameof(EmulationOffNotification);
    public const string EmulationLabel = nameof(EmulationLabel);
    public const string StateOn = nameof(StateOn);
    public const string StateOff = nameof(StateOff);
    public const string ControllerLabel = nameof(ControllerLabel);
    public const string NoControllers = nameof(NoControllers);
    public const string SettingsButton = nameof(SettingsButton);
}
