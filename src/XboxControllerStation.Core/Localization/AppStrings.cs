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
    public const string SettingsTitle = nameof(SettingsTitle);
    public const string BackButton = nameof(BackButton);
    public const string CursorSensitivityLabel = nameof(CursorSensitivityLabel);
    public const string DeadZoneLabel = nameof(DeadZoneLabel);
    public const string ScrollSpeedLabel = nameof(ScrollSpeedLabel);
    public const string LanguageLabel = nameof(LanguageLabel);
    public const string LanguageEnglish = nameof(LanguageEnglish);
    public const string LanguageRussian = nameof(LanguageRussian);
    public const string CloseDialogMessage = nameof(CloseDialogMessage);
    public const string MinimizeButton = nameof(MinimizeButton);
    public const string ExitButton = nameof(ExitButton);
}
