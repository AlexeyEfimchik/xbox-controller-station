using System.ComponentModel;
using System.Resources;
using XboxControllerStation.Core.Localization;

namespace XboxControllerStation.Core.Tests.Localization;

public class LocalizationServiceTests
{
    private static readonly ResourceManager TestResources =
        new("XboxControllerStation.Core.Tests.Localization.TestStrings", typeof(LocalizationServiceTests).Assembly);

    [Fact]
    public void DefaultLanguage_IsEnglish()
    {
        var service = new LocalizationService(TestResources);

        Assert.Equal(Language.English, service.CurrentLanguage);
    }

    [Fact]
    public void Indexer_ByDefault_ReturnsEnglishString()
    {
        var service = new LocalizationService(TestResources);

        Assert.Equal("Hello", service["Greeting"]);
    }

    [Fact]
    public void Constructor_WithInitialLanguage_UsesIt()
    {
        var service = new LocalizationService(TestResources, Language.Russian);

        Assert.Equal(Language.Russian, service.CurrentLanguage);
        Assert.Equal("Привет", service["Greeting"]);
    }

    [Fact]
    public void SetLanguage_SwitchesStringsBetweenLanguages()
    {
        var service = new LocalizationService(TestResources);

        service.SetLanguage(Language.Russian);
        Assert.Equal("Привет", service["Greeting"]);

        service.SetLanguage(Language.English);
        Assert.Equal("Hello", service["Greeting"]);
    }

    [Fact]
    public void SetLanguage_NewLanguage_RaisesPropertyChangedForLanguageAndIndexer()
    {
        var service = new LocalizationService(TestResources);
        var changed = new List<string?>();
        service.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        service.SetLanguage(Language.Russian);

        Assert.Contains(nameof(LocalizationService.CurrentLanguage), changed);
        Assert.Contains("Item[]", changed);
    }

    [Fact]
    public void SetLanguage_NewLanguage_RaisesLanguageChangedWithNewLanguage()
    {
        var service = new LocalizationService(TestResources);
        Language? received = null;
        service.LanguageChanged += (_, language) => received = language;

        service.SetLanguage(Language.Russian);

        Assert.Equal(Language.Russian, received);
    }

    [Fact]
    public void SetLanguage_SameLanguage_RaisesNothing()
    {
        var service = new LocalizationService(TestResources);
        var raised = false;
        service.PropertyChanged += (_, _) => raised = true;
        service.LanguageChanged += (_, _) => raised = true;

        service.SetLanguage(Language.English);

        Assert.False(raised);
    }

    [Fact]
    public void Indexer_UnknownKey_ThrowsKeyNotFoundException()
    {
        var service = new LocalizationService(TestResources);

        Assert.Throws<KeyNotFoundException>(() => service["Missing"]);
    }
}
