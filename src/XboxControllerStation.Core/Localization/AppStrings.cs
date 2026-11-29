using System.Resources;

namespace XboxControllerStation.Core.Localization;

public static class AppStrings
{
    public static ResourceManager ResourceManager { get; } =
        new("XboxControllerStation.Core.Localization.AppStrings", typeof(AppStrings).Assembly);

    public const string AppTitle = nameof(AppTitle);
    public const string EmulationOnNotification = nameof(EmulationOnNotification);
    public const string EmulationOffNotification = nameof(EmulationOffNotification);
}
