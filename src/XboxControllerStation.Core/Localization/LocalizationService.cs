using System.ComponentModel;
using System.Globalization;
using System.Resources;

namespace XboxControllerStation.Core.Localization;

public sealed class LocalizationService : INotifyPropertyChanged
{
    // WPF re-evaluates every indexer binding when this property name is raised.
    private const string IndexerPropertyName = "Item[]";

    private static readonly CultureInfo English = CultureInfo.GetCultureInfo("en");
    private static readonly CultureInfo Russian = CultureInfo.GetCultureInfo("ru");

    private readonly ResourceManager _resources;

    public LocalizationService(ResourceManager resources, Language initialLanguage = Language.English)
    {
        _resources = resources;
        CurrentLanguage = initialLanguage;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public event EventHandler<Language>? LanguageChanged;

    public Language CurrentLanguage { get; private set; }

    public string this[string key] =>
        _resources.GetString(key, ToCulture(CurrentLanguage))
        ?? throw new KeyNotFoundException($"Localized string '{key}' was not found.");

    public void SetLanguage(Language language)
    {
        if (language == CurrentLanguage)
        {
            return;
        }

        CurrentLanguage = language;

        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentLanguage)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(IndexerPropertyName));
        LanguageChanged?.Invoke(this, language);
    }

    private static CultureInfo ToCulture(Language language) => language switch
    {
        Language.English => English,
        Language.Russian => Russian,
        _ => throw new ArgumentOutOfRangeException(nameof(language), language, null),
    };
}
