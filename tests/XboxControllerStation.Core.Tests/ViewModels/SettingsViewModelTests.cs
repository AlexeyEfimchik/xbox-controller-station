using XboxControllerStation.Core.Localization;
using XboxControllerStation.Core.Settings;
using XboxControllerStation.Core.ViewModels;

namespace XboxControllerStation.Core.Tests.ViewModels;

public sealed class SettingsViewModelTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "xcs-tests", Guid.NewGuid().ToString("N"));
    private readonly LocalizationService _localization = new(AppStrings.ResourceManager);

    private string FilePath => Path.Combine(_folder, "settings.json");

    public void Dispose()
    {
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }

    [Fact]
    public void InitialValues_ComeFromSavedSettings()
    {
        new SettingsStore(FilePath).Save(new AppSettings(8, 10, 3, Language.English));

        var vm = CreateViewModel();

        Assert.Equal(8, vm.CursorSensitivity);
        Assert.Equal(10, vm.DeadZonePercent);
        Assert.Equal(3, vm.ScrollSpeed);
    }

    [Fact]
    public void SetCursorSensitivity_UpdatesSavesAndRaisesPropertyChanged()
    {
        var (vm, settings) = CreateViewModelWithSettings();
        var changed = CollectChanges(vm);

        vm.CursorSensitivity = 9;

        Assert.Equal(9, settings.Current.CursorSensitivity);
        Assert.Equal(9, new SettingsStore(FilePath).Load().CursorSensitivity);
        Assert.Contains(nameof(SettingsViewModel.CursorSensitivity), changed);
    }

    [Fact]
    public void SetDeadZonePercent_UpdatesSavesAndRaisesPropertyChanged()
    {
        var (vm, settings) = CreateViewModelWithSettings();
        var changed = CollectChanges(vm);

        vm.DeadZonePercent = 40;

        Assert.Equal(40, settings.Current.DeadZonePercent);
        Assert.Equal(40, new SettingsStore(FilePath).Load().DeadZonePercent);
        Assert.Contains(nameof(SettingsViewModel.DeadZonePercent), changed);
    }

    [Fact]
    public void SetScrollSpeed_UpdatesSavesAndRaisesPropertyChanged()
    {
        var (vm, settings) = CreateViewModelWithSettings();
        var changed = CollectChanges(vm);

        vm.ScrollSpeed = 2;

        Assert.Equal(2, settings.Current.ScrollSpeed);
        Assert.Equal(2, new SettingsStore(FilePath).Load().ScrollSpeed);
        Assert.Contains(nameof(SettingsViewModel.ScrollSpeed), changed);
    }

    [Fact]
    public void Ranges_MatchSettingsModel()
    {
        var vm = CreateViewModel();

        Assert.Equal(AppSettings.MinCursorSensitivity, vm.MinCursorSensitivity);
        Assert.Equal(AppSettings.MaxCursorSensitivity, vm.MaxCursorSensitivity);
        Assert.Equal(AppSettings.MinDeadZonePercent, vm.MinDeadZonePercent);
        Assert.Equal(AppSettings.MaxDeadZonePercent, vm.MaxDeadZonePercent);
        Assert.Equal(AppSettings.MinScrollSpeed, vm.MinScrollSpeed);
        Assert.Equal(AppSettings.MaxScrollSpeed, vm.MaxScrollSpeed);
    }

    [Fact]
    public void Languages_AreShownInTheirOwnLanguage()
    {
        _localization.SetLanguage(Language.Russian);

        var vm = CreateViewModel();

        Assert.Equal(
            [new LanguageOption(Language.English, "English"), new LanguageOption(Language.Russian, "Русский")],
            vm.Languages);
    }

    [Fact]
    public void SelectedLanguage_ReflectsAndChangesLocalization()
    {
        var vm = CreateViewModel();
        Assert.Equal(Language.English, vm.SelectedLanguage);

        vm.SelectedLanguage = Language.Russian;

        Assert.Equal(Language.Russian, _localization.CurrentLanguage);
    }

    [Fact]
    public void LanguageChange_RaisesPropertyChangedForSelectedLanguage()
    {
        var vm = CreateViewModel();
        var changed = CollectChanges(vm);

        _localization.SetLanguage(Language.Russian);

        Assert.Contains(nameof(SettingsViewModel.SelectedLanguage), changed);
    }

    private SettingsViewModel CreateViewModel() => CreateViewModelWithSettings().ViewModel;

    private (SettingsViewModel ViewModel, SettingsService Settings) CreateViewModelWithSettings()
    {
        var settings = new SettingsService(new SettingsStore(FilePath));
        return (new SettingsViewModel(settings, _localization), settings);
    }

    private static List<string?> CollectChanges(SettingsViewModel vm)
    {
        var changed = new List<string?>();
        vm.PropertyChanged += (_, e) => changed.Add(e.PropertyName);
        return changed;
    }
}
