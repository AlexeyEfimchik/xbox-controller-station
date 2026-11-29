using System.Windows;
using XboxControllerStation.Core.Localization;

namespace XboxControllerStation.App;

public partial class App : Application
{
    public static LocalizationService Localization { get; } = new(AppStrings.ResourceManager);
}
