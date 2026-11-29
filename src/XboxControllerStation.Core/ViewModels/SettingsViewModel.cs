using XboxControllerStation.Core.Localization;
using XboxControllerStation.Core.Settings;

namespace XboxControllerStation.Core.ViewModels;

public sealed record LanguageOption(Language Language, string DisplayName);

public sealed class SettingsViewModel : ObservableObject
{
    private readonly SettingsService _settings;
    private readonly LocalizationService _localization;

    public SettingsViewModel(SettingsService settings, LocalizationService localization)
    {
        _settings = settings;
        _localization = localization;

        Languages =
        [
            new LanguageOption(Language.English, localization[AppStrings.LanguageEnglish]),
            new LanguageOption(Language.Russian, localization[AppStrings.LanguageRussian]),
        ];

        settings.Changed += (_, _) =>
        {
            OnPropertyChanged(nameof(CursorSensitivity));
            OnPropertyChanged(nameof(DeadZonePercent));
            OnPropertyChanged(nameof(ScrollSpeed));
        };
        localization.LanguageChanged += (_, _) => OnPropertyChanged(nameof(SelectedLanguage));
    }

    public int MinCursorSensitivity => AppSettings.MinCursorSensitivity;

    public int MaxCursorSensitivity => AppSettings.MaxCursorSensitivity;

    public int MinDeadZonePercent => AppSettings.MinDeadZonePercent;

    public int MaxDeadZonePercent => AppSettings.MaxDeadZonePercent;

    public int MinScrollSpeed => AppSettings.MinScrollSpeed;

    public int MaxScrollSpeed => AppSettings.MaxScrollSpeed;

    public IReadOnlyList<LanguageOption> Languages { get; }

    public int CursorSensitivity
    {
        get => _settings.Current.CursorSensitivity;
        set => _settings.Update(_settings.Current with { CursorSensitivity = value });
    }

    public int DeadZonePercent
    {
        get => _settings.Current.DeadZonePercent;
        set => _settings.Update(_settings.Current with { DeadZonePercent = value });
    }

    public int ScrollSpeed
    {
        get => _settings.Current.ScrollSpeed;
        set => _settings.Update(_settings.Current with { ScrollSpeed = value });
    }

    public Language SelectedLanguage
    {
        get => _localization.CurrentLanguage;
        set => _localization.SetLanguage(value);
    }
}
